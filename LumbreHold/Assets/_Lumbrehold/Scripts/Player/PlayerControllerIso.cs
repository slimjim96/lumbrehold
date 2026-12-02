using System.Collections.Generic;
using UnityEngine;

namespace LUMBREHOLD
{
    /// <summary>
    /// Playable Warrior & Mage isometric action controller with mouse-aim,
    /// dodge/blink, shield block/parry, spells, and simple primitive VFX.
    /// </summary>
    [RequireComponent(typeof(CharacterController))]
    public class PlayerControllerIso : MonoBehaviour
    {
        [Header("Core Stats")]
        public float MaxHP = 100f;
        public float CurrentHP = 100f;
        public float MaxResource = 100f; // Stamina (Warrior) or Mana (Mage)
        public float CurrentResource = 100f;
        public float BaseMoveSpeed = 6.5f;

        [Header("Combat State")]
        public bool IsBlockingOrWarding;
        public float FuryTimer;
        private float _blockStartTime;
        private float _attackCooldown;
        private float _skillQCooldown;
        private float _skillECooldown;
        private float _dodgeCooldown;
        private float _capstoneCooldown;
        private int _comboStep;
        private float _comboResetTimer;
        private float _invulnTimer;
        private Vector3 _dashVelocity;
        private float _dashTimer;
        private float _verticalVelocity;

        private CharacterController _cc;
        private Camera _mainCam;
        private Transform _visualRoot;
        private GameObject _shieldOrFocusVisual;
        private GameObject _weaponVisual;

        public float QCooldownRemaining => Mathf.Max(0f, _skillQCooldown);
        public float ECooldownRemaining => Mathf.Max(0f, _skillECooldown);
        public float RCooldownRemaining => Mathf.Max(0f, _capstoneCooldown);
        public bool IsWarrior => QuestAndLootManager.Instance == null || QuestAndLootManager.Instance.SelectedClass == HeroClass.Warrior;

        private void Awake()
        {
            _cc = GetComponent<CharacterController>();
            _cc.height = 1.8f;
            _cc.radius = 0.42f;
            _cc.center = new Vector3(0f, 0.9f, 0f);
            _mainCam = Camera.main;
        }

        public void BuildGreyboxAvatar(HeroClass heroClass, HeroLineage lineage)
        {
            if (_visualRoot != null) Destroy(_visualRoot.gameObject);
            _visualRoot = new GameObject("AvatarVisual").transform;
            _visualRoot.SetParent(transform, false);

            Color bodyColor = heroClass == HeroClass.Warrior
                ? new Color(0.32f, 0.44f, 0.34f) // iron/forest warrior
                : new Color(0.24f, 0.36f, 0.52f); // woodland mage

            Color headColor = lineage == HeroLineage.SylvanFoxkin
                ? new Color(0.78f, 0.40f, 0.16f) // russet fox fur
                : (lineage == HeroLineage.FemaleHuman ? new Color(0.92f, 0.76f, 0.64f) : new Color(0.86f, 0.68f, 0.56f));

            // Body capsule
            GameObject body = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            body.transform.SetParent(_visualRoot, false);
            body.transform.localPosition = new Vector3(0f, 0.9f, 0f);
            body.transform.localScale = new Vector3(0.72f, 0.72f, 0.72f);
            body.GetComponent<Renderer>().sharedMaterial = GreyboxVisuals.MakeMaterial(bodyColor);
            Destroy(body.GetComponent<Collider>());

            // Head sphere
            GameObject head = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            head.transform.SetParent(_visualRoot, false);
            head.transform.localPosition = new Vector3(0f, 1.62f, 0f);
            head.transform.localScale = Vector3.one * 0.52f;
            head.GetComponent<Renderer>().sharedMaterial = GreyboxVisuals.MakeMaterial(headColor);
            Destroy(head.GetComponent<Collider>());

            // Fox-kin ears & bushy tail!
            if (lineage == HeroLineage.SylvanFoxkin)
            {
                GreyboxVisuals.CreateBox("EarL", new Vector3(-0.16f, 1.92f, 0f), new Vector3(0.12f, 0.24f, 0.1f), headColor, _visualRoot, false, false);
                GreyboxVisuals.CreateBox("EarR", new Vector3(0.16f, 1.92f, 0f), new Vector3(0.12f, 0.24f, 0.1f), headColor, _visualRoot, false, false);
                GameObject tail = GreyboxVisuals.CreateBox("FoxTail", new Vector3(0f, 0.55f, -0.52f), new Vector3(0.22f, 0.22f, 0.75f), headColor, _visualRoot, false, false);
                tail.transform.localRotation = Quaternion.Euler(22f, 0f, 0f);
            }

            // Weapon & Off-hand greybox props
            if (heroClass == HeroClass.Warrior)
            {
                _weaponVisual = GreyboxVisuals.CreateBox("Sword", new Vector3(0.48f, 1.05f, 0.42f), new Vector3(0.12f, 0.14f, 1.15f), new Color(0.78f, 0.82f, 0.88f), _visualRoot, false, false);
                _shieldOrFocusVisual = GreyboxVisuals.CreateBox("Shield", new Vector3(-0.48f, 1.0f, 0.25f), new Vector3(0.15f, 0.68f, 0.55f), new Color(0.55f, 0.36f, 0.20f), _visualRoot, false, false);
            }
            else
            {
                _weaponVisual = GreyboxVisuals.CreateBox("Staff", new Vector3(0.46f, 1.15f, 0.32f), new Vector3(0.11f, 1.55f, 0.11f), new Color(0.42f, 0.28f, 0.16f), _visualRoot, false, false);
                GreyboxVisuals.CreateBox("StaffOrb", new Vector3(0.46f, 1.98f, 0.32f), Vector3.one * 0.26f, new Color(0.2f, 0.88f, 1f), _visualRoot, true, false);
                _shieldOrFocusVisual = GreyboxVisuals.CreateBox("LanternFocus", new Vector3(-0.44f, 1.0f, 0.28f), Vector3.one * 0.24f, new Color(1f, 0.72f, 0.2f), _visualRoot, true, false);
            }

            MaxHP = heroClass == HeroClass.Warrior ? 120f : 90f;
            CurrentHP = MaxHP;
            MaxResource = 100f;
            CurrentResource = MaxResource;
        }

        public void OnLevelUp()
        {
            MaxHP += 15f;
            MaxResource += 10f;
            CurrentHP = MaxHP;
            CurrentResource = MaxResource;
        }

        private void Update()
        {
            var mgr = QuestAndLootManager.Instance;
            if (mgr == null || !mgr.GameStarted) return;
            if (PrototypeHUD.IsBlockingGameplayInput) return;

            if (_mainCam == null) _mainCam = Camera.main;

            TickTimers();
            HandleMovement();
            HandleAiming();
            HandleCombatInputs();
            HandleConsumables();
        }

        private void TickTimers()
        {
            float dt = Time.deltaTime;
            if (_attackCooldown > 0f) _attackCooldown -= dt;
            if (_skillQCooldown > 0f) _skillQCooldown -= dt;
            if (_skillECooldown > 0f) _skillECooldown -= dt;
            if (_dodgeCooldown > 0f) _dodgeCooldown -= dt;
            if (_capstoneCooldown > 0f) _capstoneCooldown -= dt;
            if (_invulnTimer > 0f) _invulnTimer -= dt;
            if (FuryTimer > 0f) FuryTimer -= dt;
            if (_comboResetTimer > 0f)
            {
                _comboResetTimer -= dt;
                if (_comboResetTimer <= 0f) _comboStep = 0;
            }

            // Passive Stamina / Mana regen
            float regen = IsWarrior ? 22f : 14f;
            if (IsBlockingOrWarding) regen *= 0.25f;
            CurrentResource = Mathf.Min(MaxResource, CurrentResource + regen * dt);

            if (QuestAndLootManager.Instance.HasWellFedBuff && CurrentHP < MaxHP)
            {
                CurrentHP = Mathf.Min(MaxHP, CurrentHP + 1.5f * dt);
            }
        }

        private void HandleMovement()
        {
            Vector3 move;
            if (_dashTimer > 0f)
            {
                _dashTimer -= Time.deltaTime;
                move = _dashVelocity;
            }
            else
            {
                Vector2 input = IsoInput.GetMoveAxis();
                // Align WASD to 45-degree isometric camera
                Vector3 isoForward = new Vector3(1f, 0f, 1f).normalized;
                Vector3 isoRight = new Vector3(1f, 0f, -1f).normalized;
                Vector3 dir = (isoForward * input.y + isoRight * input.x);
                if (dir.sqrMagnitude > 1f) dir.Normalize();

                float speed = BaseMoveSpeed + QuestAndLootManager.Instance.MoveSpeedBonus;
                if (IsBlockingOrWarding) speed *= 0.55f;
                if (FuryTimer > 0f) speed *= 1.2f;
                move = dir * speed;
            }

            if (_cc.isGrounded && _verticalVelocity < 0f) _verticalVelocity = -2f;
            _verticalVelocity -= 24f * Time.deltaTime;
            move.y = _verticalVelocity;

            _cc.Move(move * Time.deltaTime);

            // Safety respawn if player somehow drops off a misty cliff edge
            if (transform.position.y < -8f)
            {
                _cc.enabled = false;
                transform.position = new Vector3(0f, 1.5f, 0f);
                _cc.enabled = true;
                QuestAndLootManager.Instance.ShowToast("Pulled back from the forest mist!");
            }
        }

        private void HandleAiming()
        {
            if (_mainCam == null) return;
            Ray ray = _mainCam.ScreenPointToRay(IsoInput.GetMousePosition());
            Plane ground = new Plane(Vector3.up, new Vector3(0f, transform.position.y, 0f));
            if (ground.Raycast(ray, out float enter))
            {
                Vector3 hit = ray.GetPoint(enter);
                Vector3 lookDir = hit - transform.position;
                lookDir.y = 0f;
                if (lookDir.sqrMagnitude > 0.05f)
                {
                    transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(lookDir), 18f * Time.deltaTime);
                }
            }
        }

        private void HandleCombatInputs()
        {
            // Right-Click: Warrior Shield Block/Parry OR Mage Arcane Ward
            if (IsoInput.GetMouseButtonDown(1))
            {
                IsBlockingOrWarding = true;
                _blockStartTime = Time.time;
                if (!IsWarrior && CurrentResource >= 12f)
                {
                    CurrentResource -= 12f;
                    CastArcaneWardPush();
                }
            }
            if (!IsoInput.GetMouseButton(1))
            {
                IsBlockingOrWarding = false;
            }

            // Left-Click: Primary Attack
            if (IsoInput.GetMouseButtonDown(0) && _attackCooldown <= 0f)
            {
                if (IsWarrior) PerformWarriorMelee();
                else PerformMageBolt();
            }

            // Space: Dodge-Roll (Warrior) / Arcane Blink (Mage)
            if (IsoInput.GetKeyDown(IsoKey.Space) && _dodgeCooldown <= 0f)
            {
                PerformMobility();
            }

            // Q: Shield Bash / Flame Burst
            if (IsoInput.GetKeyDown(IsoKey.Q) && _skillQCooldown <= 0f)
            {
                if (IsWarrior) PerformShieldBash();
                else PerformFlameBurst();
            }

            // E: Heroic Leap / Root Snare
            if (IsoInput.GetKeyDown(IsoKey.E) && _skillECooldown <= 0f)
            {
                if (IsWarrior) PerformHeroicLeap();
                else PerformRootSnare();
            }

            // R: Capstone (unlocked once 3+ skills or Capstone unlocked)
            if (IsoInput.GetKeyDown(IsoKey.R) && _capstoneCooldown <= 0f)
            {
                var mgr = QuestAndLootManager.Instance;
                if (mgr.HasSkill("Ironbark Fury") || mgr.HasSkill("Hearthtempest"))
                {
                    PerformCapstone();
                }
            }
        }

        private void HandleConsumables()
        {
            var mgr = QuestAndLootManager.Instance;
            if (IsoInput.GetKeyDown(IsoKey.Alpha1) && mgr.HealthPotions > 0 && CurrentHP < MaxHP)
            {
                mgr.HealthPotions--;
                CurrentHP = Mathf.Min(MaxHP, CurrentHP + MaxHP * 0.45f);
                SpawnPulseVFX(transform.position + Vector3.up, new Color(0.2f, 0.95f, 0.4f), 1.4f);
                mgr.ShowToast("Used Health Potion!");
            }
            if (IsoInput.GetKeyDown(IsoKey.Alpha2) && mgr.Tonics > 0 && CurrentResource < MaxResource)
            {
                mgr.Tonics--;
                CurrentResource = Mathf.Min(MaxResource, CurrentResource + 60f);
                SpawnPulseVFX(transform.position + Vector3.up, new Color(0.25f, 0.85f, 1f), 1.4f);
                mgr.ShowToast(IsWarrior ? "Used Stamina Tonic!" : "Used Mana Tonic!");
            }
        }

        private void PerformWarriorMelee()
        {
            var mgr = QuestAndLootManager.Instance;
            _comboStep = (_comboStep % 3) + 1;
            _comboResetTimer = 1.2f;
            _attackCooldown = FuryTimer > 0f ? 0.25f : 0.38f;

            bool wideCleave = _comboStep == 3 && mgr.HasSkill("Wide Cleave");
            float radius = wideCleave ? 3.4f : 2.3f;
            float dmg = (16f + mgr.WeaponBonusDamage) * (_comboStep == 3 ? 1.45f : 1f);
            if (FuryTimer > 0f) dmg *= 1.3f;

            Vector3 hitCenter = transform.position + transform.forward * (wideCleave ? 0.8f : 1.4f);
            SpawnPulseVFX(hitCenter + Vector3.up * 0.9f, new Color(1f, 0.85f, 0.45f), radius * 0.7f);

            foreach (var enemy in FindEnemiesInRadius(hitCenter, radius))
            {
                enemy.TakeDamage(dmg, transform.forward * (_comboStep == 3 ? 4f : 1.5f), 0f);
            }
        }

        private void PerformMageBolt()
        {
            var mgr = QuestAndLootManager.Instance;
            if (CurrentResource < 6f) return;
            CurrentResource -= 6f;
            _attackCooldown = 0.34f;

            Vector3 origin = transform.position + Vector3.up * 1.1f + transform.forward * 0.7f;
            float dmg = 17f + mgr.WeaponBonusDamage;
            SpawnProjectile(origin, transform.forward, 19f, dmg, new Color(0.2f, 0.9f, 1f), mgr.HasSkill("Chain Spark"));
        }

        private void PerformShieldBash()
        {
            if (CurrentResource < 18f) return;
            CurrentResource -= 18f;
            _skillQCooldown = 4.5f;

            var mgr = QuestAndLootManager.Instance;
            Vector3 center = transform.position + transform.forward * 1.5f;
            SpawnPulseVFX(center + Vector3.up, new Color(1f, 0.7f, 0.2f), 2.2f);
            foreach (var enemy in FindEnemiesInRadius(center, 2.4f))
            {
                float mult = (mgr.HasSkill("Shatter Bash") && enemy.IsStunned) ? 2f : 1f;
                enemy.TakeDamage((14f + mgr.WeaponBonusDamage) * mult, transform.forward * 5f, 2.0f);
            }
        }

        private void PerformHeroicLeap()
        {
            if (CurrentResource < 22f) return;
            CurrentResource -= 22f;
            _skillECooldown = 5.5f;

            // Leap forward (can clear small gaps to floating chests!)
            _dashVelocity = transform.forward * 15f;
            _dashTimer = 0.32f;
            _verticalVelocity = 8.5f;
            _invulnTimer = 0.35f;

            var mgr = QuestAndLootManager.Instance;
            float radius = mgr.HasSkill("Quake Slam") ? 3.8f : 2.6f;
            SpawnPulseVFX(transform.position + transform.forward * 3.8f + Vector3.up * 0.5f, new Color(1f, 0.65f, 0.15f), radius);
            foreach (var enemy in FindEnemiesInRadius(transform.position + transform.forward * 3.8f, radius))
            {
                enemy.TakeDamage(24f + mgr.WeaponBonusDamage, transform.forward * 3f, 0.8f);
            }
        }

        private void PerformFlameBurst()
        {
            if (CurrentResource < 24f) return;
            CurrentResource -= 24f;
            _skillQCooldown = 4.5f;

            var mgr = QuestAndLootManager.Instance;
            Vector3 target = transform.position + transform.forward * 5.2f;
            SpawnPulseVFX(target + Vector3.up * 0.6f, new Color(1f, 0.42f, 0.08f), 3.4f);

            foreach (var enemy in FindEnemiesInRadius(target, 3.4f))
            {
                enemy.TakeDamage(28f + mgr.WeaponBonusDamage, (enemy.transform.position - target).normalized * 3f, 0.4f);
            }
        }

        private void PerformRootSnare()
        {
            if (CurrentResource < 20f) return;
            CurrentResource -= 20f;
            _skillECooldown = 6f;

            Vector3 target = transform.position + transform.forward * 5f;
            SpawnPulseVFX(target + Vector3.up * 0.4f, new Color(0.25f, 0.85f, 0.35f), 3.2f);
            foreach (var enemy in FindEnemiesInRadius(target, 3.2f))
            {
                enemy.ApplyRootSnare(3.0f);
                if (QuestAndLootManager.Instance.HasSkill("Thornguard Roots"))
                {
                    enemy.TakeDamage(14f, Vector3.zero, 0f);
                    CurrentResource = Mathf.Min(MaxResource, CurrentResource + 10f);
                }
            }
        }

        private void CastArcaneWardPush()
        {
            SpawnPulseVFX(transform.position + Vector3.up, new Color(0.35f, 0.9f, 1f), 3.2f);
            foreach (var enemy in FindEnemiesInRadius(transform.position, 3.2f))
            {
                Vector3 push = (enemy.transform.position - transform.position).normalized;
                enemy.TakeDamage(8f, push * 7f, 0.6f);
            }
        }

        private void PerformMobility()
        {
            var mgr = QuestAndLootManager.Instance;
            float cost = (IsWarrior && mgr.HasSkill("Relentless Stride")) ? 12f : 18f;
            if (CurrentResource < cost) return;
            CurrentResource -= cost;
            _dodgeCooldown = 1.1f;
            _invulnTimer = 0.35f;

            if (IsWarrior)
            {
                _dashVelocity = transform.forward * 14f;
                _dashTimer = 0.24f;
                SpawnPulseVFX(transform.position + Vector3.up * 0.5f, Color.white, 1.1f);
            }
            else
            {
                // Arcane Blink — teleports forward across floating gaps!
                Vector3 startPos = transform.position;
                SpawnPulseVFX(startPos + Vector3.up, new Color(0.25f, 0.9f, 1f), 1.4f);
                _cc.Move(transform.forward * 5.2f);
                SpawnPulseVFX(transform.position + Vector3.up, new Color(0.25f, 0.9f, 1f), 1.4f);

                if (mgr.HasSkill("Blink Nova"))
                {
                    foreach (var enemy in FindEnemiesInRadius(startPos, 2.8f))
                        enemy.TakeDamage(20f, Vector3.zero, 0.4f);
                }
            }
        }

        private void PerformCapstone()
        {
            _capstoneCooldown = 30f;
            if (IsWarrior)
            {
                FuryTimer = 8f;
                SpawnPulseVFX(transform.position + Vector3.up, new Color(1f, 0.85f, 0.2f), 3.5f);
                QuestAndLootManager.Instance.ShowToast("IRONBARK FURY ACTIVATED!");
            }
            else
            {
                Vector3 center = transform.position + transform.forward * 5.5f;
                SpawnPulseVFX(center + Vector3.up, new Color(1f, 0.5f, 0.1f), 5.0f);
                foreach (var enemy in FindEnemiesInRadius(center, 5.0f))
                    enemy.TakeDamage(55f, Vector3.zero, 1.5f);
                QuestAndLootManager.Instance.ShowToast("HEARTHTEMPEST UNLEASHED!");
            }
        }

        public void TakeDamage(float amount, EnemyAIPrototype attacker = null)
        {
            if (_invulnTimer > 0f) return;

            if (IsBlockingOrWarding)
            {
                bool timedParry = (Time.time - _blockStartTime) < 0.35f;
                if (timedParry && IsWarrior)
                {
                    SpawnPulseVFX(transform.position + Vector3.up, new Color(1f, 0.95f, 0.4f), 2.0f);
                    if (attacker != null) attacker.TakeDamage(10f, -transform.forward * 3f, 1.8f);
                    if (QuestAndLootManager.Instance.HasSkill("Staggering Parry"))
                        CurrentResource = Mathf.Min(MaxResource, CurrentResource + 30f);
                    QuestAndLootManager.Instance.ShowToast("PARRIED!", 1.5f);
                    return;
                }
                amount *= 0.3f;
            }

            CurrentHP -= amount;
            if (CurrentHP <= 0f)
            {
                // Cozy respawn back in the Tavern!
                CurrentHP = MaxHP;
                CurrentResource = MaxResource;
                _cc.enabled = false;
                transform.position = new Vector3(0f, 1.2f, 0f);
                _cc.enabled = true;
                QuestAndLootManager.Instance.ShowToast("Defeated! Woke up safely by The Bramblehearth Tavern fire.", 4.5f);
            }
        }

        private List<EnemyAIPrototype> FindEnemiesInRadius(Vector3 center, float radius)
        {
            List<EnemyAIPrototype> hits = new List<EnemyAIPrototype>();
            foreach (var enemy in FindObjectsByType<EnemyAIPrototype>(FindObjectsSortMode.None))
            {
                if (enemy == null || enemy.IsDead) continue;
                Vector3 delta = enemy.transform.position - center;
                delta.y = 0f;
                if (delta.magnitude <= radius) hits.Add(enemy);
            }
            return hits;
        }

        private void SpawnProjectile(Vector3 start, Vector3 dir, float speed, float damage, Color color, bool chain)
        {
            GameObject bolt = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            bolt.name = "RunicBolt";
            bolt.transform.position = start;
            bolt.transform.localScale = Vector3.one * 0.32f;
            bolt.GetComponent<Renderer>().sharedMaterial = GreyboxVisuals.MakeMaterial(color, true, 2.2f);
            Destroy(bolt.GetComponent<Collider>());

            var proj = bolt.AddComponent<SimpleProjectile>();
            proj.Init(dir.normalized * speed, damage, chain);
        }

        public static void SpawnPulseVFX(Vector3 pos, Color color, float size)
        {
            GameObject fx = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            fx.name = "PulseVFX";
            fx.transform.position = pos;
            fx.transform.localScale = Vector3.one * 0.3f;
            fx.GetComponent<Renderer>().sharedMaterial = GreyboxVisuals.MakeMaterial(color, true, 2f);
            Destroy(fx.GetComponent<Collider>());
            var anim = fx.AddComponent<QuickPulseFX>();
            anim.TargetScale = size;
        }
    }

    public class SimpleProjectile : MonoBehaviour
    {
        private Vector3 _vel;
        private float _dmg;
        private bool _chain;
        private float _life = 1.4f;

        public void Init(Vector3 vel, float dmg, bool chain)
        {
            _vel = vel;
            _dmg = dmg;
            _chain = chain;
        }

        private void Update()
        {
            transform.position += _vel * Time.deltaTime;
            _life -= Time.deltaTime;
            if (_life <= 0f) { Destroy(gameObject); return; }

            foreach (var enemy in FindObjectsByType<EnemyAIPrototype>(FindObjectsSortMode.None))
            {
                if (enemy == null || enemy.IsDead) continue;
                if (Vector3.Distance(transform.position, enemy.transform.position + Vector3.up) < 1.15f)
                {
                    enemy.TakeDamage(_dmg, _vel.normalized * 1.5f, 0f);
                    if (_chain)
                    {
                        foreach (var other in FindObjectsByType<EnemyAIPrototype>(FindObjectsSortMode.None))
                        {
                            if (other != enemy && !other.IsDead && Vector3.Distance(enemy.transform.position, other.transform.position) < 5f)
                            {
                                other.TakeDamage(_dmg * 0.6f, Vector3.zero, 0f);
                                break;
                            }
                        }
                    }
                    Destroy(gameObject);
                    return;
                }
            }
        }
    }

    public class QuickPulseFX : MonoBehaviour
    {
        public float TargetScale = 2f;
        private float _t;

        private void Update()
        {
            _t += Time.deltaTime * 4.5f;
            float s = Mathf.Lerp(0.25f, TargetScale, _t);
            transform.localScale = new Vector3(s, s * 0.35f, s);
            if (_t >= 1f) Destroy(gameObject);
        }
    }
}
