using UnityEngine;

namespace LUMBREHOLD
{
    public enum EnemyKind { Bandit, MossBoar, GrimfangBoss }

    /// <summary>
    /// Simple, readable enemy AI for Board 1 greybox:
    /// - Bandit: chases and swings
    /// - Giant Moss-Boar: telegraphs a bright red charge line then rushes!
    /// - Grimfang Boss: heavy telegraphed cleave + summons 2 bandits at 50% HP
    /// </summary>
    public class EnemyAIPrototype : MonoBehaviour
    {
        public EnemyKind Kind = EnemyKind.Bandit;
        public string DisplayName = "Woodland Bandit";
        public float MaxHP = 55f;
        public float CurrentHP = 55f;
        public float MoveSpeed = 3.4f;
        public float AggroRange = 10f;
        public float AttackRange = 2.0f;
        public float AttackDamage = 12f;
        public int XPReward = 35;
        public int GoldReward = 15;

        public bool IsDead { get; private set; }
        public bool IsStunned => _stunTimer > 0f;

        private Transform _player;
        private PlayerControllerIso _playerCtrl;
        private Vector3 _homePos;
        private float _attackCooldown;
        private float _stunTimer;
        private float _rootTimer;
        private float _telegraphTimer;
        private float _chargeTimer;
        private Vector3 _chargeDir;
        private bool _spawnedReinforcements;
        private GameObject _telegraphBar;
        private Transform _hpFillBar;
        private Renderer _bodyRenderer;
        private Color _baseColor;
        private float _flashTimer;

        public void Init(EnemyKind kind, Vector3 spawnPos)
        {
            Kind = kind;
            _homePos = spawnPos;
            transform.position = spawnPos;

            switch (kind)
            {
                case EnemyKind.Bandit:
                    DisplayName = "Highway Bandit";
                    MaxHP = 50f;
                    MoveSpeed = 3.5f;
                    AttackDamage = 11f;
                    XPReward = 35;
                    GoldReward = 15;
                    BuildPrimitiveBody(new Color(0.68f, 0.22f, 0.20f), new Vector3(0.8f, 0.85f, 0.8f));
                    break;

                case EnemyKind.MossBoar:
                    DisplayName = "Giant Moss-Boar";
                    MaxHP = 85f;
                    MoveSpeed = 3.2f;
                    AttackRange = 6.5f;
                    AttackDamage = 18f;
                    XPReward = 55;
                    GoldReward = 25;
                    BuildBoarBody();
                    break;

                case EnemyKind.GrimfangBoss:
                    DisplayName = "Grimfang the Bandit Captain";
                    MaxHP = 180f;
                    MoveSpeed = 3.6f;
                    AggroRange = 12f;
                    AttackRange = 2.6f;
                    AttackDamage = 22f;
                    XPReward = 110;
                    GoldReward = 60;
                    BuildPrimitiveBody(new Color(0.85f, 0.12f, 0.14f), new Vector3(1.15f, 1.25f, 1.15f));
                    break;
            }
            CurrentHP = MaxHP;
            BuildOverheadHPBar();
        }

        private void BuildPrimitiveBody(Color color, Vector3 scale)
        {
            _baseColor = color;
            GameObject body = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            body.transform.SetParent(transform, false);
            body.transform.localPosition = new Vector3(0f, scale.y, 0f);
            body.transform.localScale = scale;
            _bodyRenderer = body.GetComponent<Renderer>();
            _bodyRenderer.sharedMaterial = GreyboxVisuals.MakeMaterial(color);

            if (Kind == EnemyKind.GrimfangBoss)
            {
                // Heavy cape & broad axe silhouette
                GreyboxVisuals.CreateBox("BossAxe", new Vector3(0.75f, 1.3f, 0.55f), new Vector3(0.18f, 0.45f, 1.45f), new Color(0.85f, 0.85f, 0.9f), transform, false, false);
                GreyboxVisuals.CreateBox("BossCrown", new Vector3(0f, 2.45f, 0f), new Vector3(0.6f, 0.25f, 0.6f), new Color(0.95f, 0.72f, 0.15f), transform, true, false);
            }
        }

        private void BuildBoarBody()
        {
            _baseColor = new Color(0.36f, 0.26f, 0.18f);
            GameObject torso = GreyboxVisuals.CreateBox("BoarBody", new Vector3(0f, 0.75f, 0f), new Vector3(1.15f, 0.95f, 1.75f), _baseColor, transform);
            _bodyRenderer = torso.GetComponent<Renderer>();
            // Mossy ridge & white tusks
            GreyboxVisuals.CreateBox("MossBack", new Vector3(0f, 1.28f, 0f), new Vector3(0.95f, 0.25f, 1.35f), new Color(0.22f, 0.58f, 0.20f), transform, false, false);
            GreyboxVisuals.CreateBox("TuskL", new Vector3(-0.32f, 0.65f, 0.98f), new Vector3(0.12f, 0.16f, 0.42f), Color.white, transform, false, false);
            GreyboxVisuals.CreateBox("TuskR", new Vector3(0.32f, 0.65f, 0.98f), new Vector3(0.12f, 0.16f, 0.42f), Color.white, transform, false, false);
        }

        private void BuildOverheadHPBar()
        {
            float y = Kind == EnemyKind.GrimfangBoss ? 3.1f : (Kind == EnemyKind.MossBoar ? 2.0f : 2.35f);
            GameObject bg = GreyboxVisuals.CreateBox("HP_BG", new Vector3(0f, y, 0f), new Vector3(1.5f, 0.16f, 0.12f), new Color(0.12f, 0.12f, 0.12f), transform, false, false);
            GameObject fill = GreyboxVisuals.CreateBox("HP_Fill", new Vector3(0f, y + 0.01f, -0.02f), new Vector3(1.44f, 0.12f, 0.13f), new Color(0.92f, 0.2f, 0.2f), transform, true, false);
            _hpFillBar = fill.transform;
        }

        private void Update()
        {
            if (IsDead) return;
            var mgr = QuestAndLootManager.Instance;
            if (mgr == null || !mgr.GameStarted) return;

            if (_player == null)
            {
                _playerCtrl = FindFirstObjectByType<PlayerControllerIso>();
                if (_playerCtrl != null) _player = _playerCtrl.transform;
                return;
            }

            if (_flashTimer > 0f)
            {
                _flashTimer -= Time.deltaTime;
                if (_flashTimer <= 0f && _bodyRenderer != null)
                    _bodyRenderer.sharedMaterial = GreyboxVisuals.MakeMaterial(_baseColor);
            }

            if (_attackCooldown > 0f) _attackCooldown -= Time.deltaTime;
            if (_stunTimer > 0f) { _stunTimer -= Time.deltaTime; return; }
            if (_rootTimer > 0f) { _rootTimer -= Time.deltaTime; }

            // Handle active boar charge or boss telegraph
            if (_telegraphTimer > 0f)
            {
                _telegraphTimer -= Time.deltaTime;
                if (_telegraphTimer <= 0f) ExecuteTelegraphedAttack();
                return;
            }

            if (_chargeTimer > 0f)
            {
                _chargeTimer -= Time.deltaTime;
                transform.position += _chargeDir * (12.5f * Time.deltaTime);
                if (Vector3.Distance(transform.position, _player.position) < 1.55f)
                {
                    _playerCtrl.TakeDamage(AttackDamage, this);
                    _chargeTimer = 0f;
                }
                return;
            }

            Vector3 toPlayer = _player.position - transform.position;
            toPlayer.y = 0f;
            float dist = toPlayer.magnitude;

            if (dist > AggroRange) return;

            if (toPlayer.sqrMagnitude > 0.01f)
                transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(toPlayer), 10f * Time.deltaTime);

            if (dist <= AttackRange && _attackCooldown <= 0f)
            {
                StartAttack(toPlayer.normalized);
            }
            else if (dist > 1.7f && _rootTimer <= 0f)
            {
                transform.position += toPlayer.normalized * (MoveSpeed * Time.deltaTime);
            }
        }

        private void StartAttack(Vector3 dir)
        {
            if (Kind == EnemyKind.MossBoar)
            {
                _chargeDir = dir;
                _telegraphTimer = 0.75f;
                _attackCooldown = 3.2f;
                ShowTelegraph(transform.position + dir * 3.5f + Vector3.up * 0.1f, new Vector3(1.4f, 0.08f, 6.8f), Quaternion.LookRotation(dir));
            }
            else if (Kind == EnemyKind.GrimfangBoss)
            {
                _chargeDir = dir;
                _telegraphTimer = 0.65f;
                _attackCooldown = 2.1f;
                ShowTelegraph(transform.position + dir * 1.8f + Vector3.up * 0.1f, new Vector3(3.4f, 0.08f, 3.2f), Quaternion.LookRotation(dir));
            }
            else
            {
                _attackCooldown = 1.45f;
                PlayerControllerIso.SpawnPulseVFX(transform.position + dir * 1.2f + Vector3.up, new Color(1f, 0.3f, 0.25f), 1.3f);
                if (Vector3.Distance(transform.position, _player.position) <= AttackRange + 0.5f)
                    _playerCtrl.TakeDamage(AttackDamage, this);
            }
        }

        private void ShowTelegraph(Vector3 pos, Vector3 scale, Quaternion rot)
        {
            if (_telegraphBar != null) Destroy(_telegraphBar);
            _telegraphBar = GreyboxVisuals.CreateBox("Telegraph", pos, scale, new Color(1f, 0.12f, 0.12f), null, true, false);
            _telegraphBar.transform.rotation = rot;
        }

        private void ExecuteTelegraphedAttack()
        {
            if (_telegraphBar != null) Destroy(_telegraphBar);

            if (Kind == EnemyKind.MossBoar)
            {
                _chargeTimer = 0.55f;
            }
            else if (Kind == EnemyKind.GrimfangBoss)
            {
                Vector3 hitPos = transform.position + _chargeDir * 1.8f;
                PlayerControllerIso.SpawnPulseVFX(hitPos + Vector3.up * 0.7f, new Color(1f, 0.2f, 0.15f), 3.4f);
                if (Vector3.Distance(hitPos, _player.position) <= 2.7f)
                    _playerCtrl.TakeDamage(AttackDamage, this);
            }
        }

        public void ApplyRootSnare(float duration)
        {
            _rootTimer = Mathf.Max(_rootTimer, duration);
            PlayerControllerIso.SpawnPulseVFX(transform.position + Vector3.up * 0.4f, new Color(0.2f, 0.9f, 0.3f), 1.6f);
        }

        public void TakeDamage(float dmg, Vector3 knockback, float stunDuration)
        {
            if (IsDead) return;
            CurrentHP -= dmg;
            _stunTimer = Mathf.Max(_stunTimer, stunDuration);
            transform.position += knockback * 0.18f;

            if (_bodyRenderer != null)
            {
                _bodyRenderer.sharedMaterial = GreyboxVisuals.MakeMaterial(Color.white, true);
                _flashTimer = 0.12f;
            }

            if (_hpFillBar != null)
            {
                float ratio = Mathf.Clamp01(CurrentHP / MaxHP);
                _hpFillBar.localScale = new Vector3(1.44f * ratio, 0.12f, 0.13f);
            }

            // Grimfang 50% HP reinforcements beat!
            if (Kind == EnemyKind.GrimfangBoss && !_spawnedReinforcements && CurrentHP <= MaxHP * 0.5f && CurrentHP > 0f)
            {
                _spawnedReinforcements = true;
                QuestAndLootManager.Instance.ShowToast("Grimfang whistles! 2 Bandits rush into the fray!", 3.5f);
                SpawnHelperBandit(transform.position + new Vector3(-3f, 0f, -2f));
                SpawnHelperBandit(transform.position + new Vector3(3f, 0f, -2f));
            }

            if (CurrentHP <= 0f) Die();
        }

        private void SpawnHelperBandit(Vector3 pos)
        {
            GameObject go = new GameObject("BanditReinforcement");
            var ai = go.AddComponent<EnemyAIPrototype>();
            ai.Init(EnemyKind.Bandit, pos);
            ai.MaxHP = 35f;
            ai.CurrentHP = 35f;
        }

        private void Die()
        {
            IsDead = true;
            if (_telegraphBar != null) Destroy(_telegraphBar);

            var mgr = QuestAndLootManager.Instance;
            if (mgr != null)
            {
                string tag = Kind == EnemyKind.GrimfangBoss ? "Grimfang" : Kind.ToString();
                mgr.OnEnemyKilled(tag, XPReward, GoldReward);
                if (mgr.HasSkill("Hearthplate Grit") && _playerCtrl != null)
                    _playerCtrl.CurrentHP = Mathf.Min(_playerCtrl.MaxHP, _playerCtrl.CurrentHP + _playerCtrl.MaxHP * 0.10f);
            }

            PlayerControllerIso.SpawnPulseVFX(transform.position + Vector3.up, new Color(1f, 0.85f, 0.3f), 1.8f);
            Destroy(gameObject);
        }
    }
}
