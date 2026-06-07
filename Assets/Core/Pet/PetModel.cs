using UnityEngine;
using System.Collections.Generic;
using System.Collections;
using DentedPixel;                  // LeanTween
using System;


#if UNITY_EDITOR
using UnityEditor;
using UnityEditorInternal;
#endif

namespace PetCareGame
{
    /// <summary>
    /// Controls the visual representation, feedback animations and mood‑based
    /// facial expressions of a pet character.
    /// </summary>
    [AddComponentMenu("Pet Care Game/Pet Model Controller")]
    public partial class PetModel : MonoBehaviour
    {
        #region ░░ Facial Expressions ░░ ---------------------------------------------------------

        [System.Serializable]
        public class ExpressionEntry
        {
            [Tooltip("Unique identifier used in code.")]
            public string id = "happy";

            [Tooltip("Objects that compose this expression (sprites, meshes, etc.).")]
            public GameObject[] objects;
        }

        [System.Serializable] public enum CharacterType { Model2D, Model3D }
        [System.Serializable] public struct CharacterObjects { public string slotId; public CharacterObject[] items; }
        [System.Serializable] public struct CharacterObject { public string itemId; public GameObject[] Objects; }
        [Header("Appearance Settings")]
        [Tooltip("The main sprite renderer to apply the pet's base color.")]
        public CharacterType modelType;
        public bool changeMaterial;
        public Material[] bodyMaterials;
        public SpriteRenderer[] bodyRenderer2D;     
        public Renderer[] bodyRenderer3D;

        [Header("Pet Items")]
        public CharacterObjects[] objectsToActivate;

        [Header("Facial Expressions")]
        public List<ExpressionEntry> expressions = new();

        public GameObject[] dirtLevels;
        public GameObject[] foamLevels;

        /// <summary>Activates any number of expression IDs. Omitting IDs hides all.</summary>
        public void SetExpressions(params string[] ids)
        {
            foreach (var e in expressions)
            {
                bool active = ids != null && System.Array.Exists(ids, x => x == e.id);
                foreach (var go in e.objects) if (go) go.SetActive(active);
            }
        }

        /// <inheritdoc cref="SetExpressions(string[])"/>
        public void SetExpressions(float time, params string[] ids)
        {
            SetExpressions(ids);
            StartCoroutine(ResetMoodExpression(time));
        }

        #endregion



        #region ░░ Animation Settings ░░ ---------------------------------------------------------

        [Header("Animation Modes")]
        public bool playLeanTweens = true;
        public bool playAnimationClips = false;
        public bool playJumpInMinigame = false;
        [Header("Animation Clips (optional)")]
        public Animator clipAnimator;

        public AnimationClip idleClip, hitClip, happyClip, angryClip, eatingClip,
                              jumpClip, affectionClip, sadClip, tiredClip;

        [Header("LeanTween Parameters")]
        public float breathingScaleAmp = 0.05f, breathingCycle = 1.6f;
        public float hitBounce = 0.15f, hitDuration = 0.25f;
        public float happyBounce = 0.25f, happyDur = 0.4f; public int happyLoops = 3;
        public float angryShake = 10f, angryDur = 0.6f;
        public float eatScaleAmp = 0.1f, eatCycle = 0.5f; public int eatLoops = 4;
        public float jumpHeight = 0.4f, jumpDur = 0.35f;
        public float affectionPunch = 0.15f;
        public float sadDroop = 0.2f;
        public float tiredWobble = 4f;

        #endregion



        #region ░░ Audio Settings ░░ -------------------------------------------------------------

        [Header("Audio Clips")]
        public AudioClip idleClipSfx, hitClipSfx, happyClipSfx, angryClipSfx,
                         eatClipSfx, jumpClipSfx, affectionClipSfx,
                         sadClipSfx, tiredClipSfx;

        #endregion



        #region ░░ Internals ░░ ------------------------------------------------------------------

        private enum State { None, Idle, Hit, Happy, Angry, Eating, Jump, Affection, Sad, Tired }
        private State current = State.None;

        private LTDescr activeTween;
        private Vector3 startScale, startPos;
        private Quaternion startRot;
        /// <summary>Coroutine handler for the live stat-decay loop.</summary>
        private Coroutine statUpdater;
        private void Awake()
        {
            startScale = transform.localScale;
            startPos = transform.localPosition;
            startRot = transform.localRotation;
        }

        private void OnEnable()
        {
            PlayIdle();

            if (Application.isPlaying)
            {
                string mood = GameInstance.Instance != null ? GameInstance.Instance.GetCurrentPetMood() : null;
                if (!string.IsNullOrEmpty(mood))
                    SetExpressions(mood);

                UpdateColor();
                ApplyEquippedClothes();
                InitStatDecay();
            }
        }

        /// <summary>Updates the renderer to the color stored in <see cref="PlayerSave"/>.</summary>
        public void UpdateColor()
        {
            if (changeMaterial)
            {
                foreach(Material bodyMaterial in bodyMaterials)
                {
                    bodyMaterial.color = PlayerSave.GetPetColor();
                }
            }

            if(modelType == CharacterType.Model2D)
            {
                foreach(SpriteRenderer bodyPart in bodyRenderer2D)
                {
                    bodyPart.color = PlayerSave.GetPetColor();
                }
                return;
            }
            
            
            foreach(Renderer bodyPart in bodyRenderer3D)
            {
                bodyPart.material.color = PlayerSave.GetPetColor();
            }
        }

        /// <summary>
        /// Activates only the objects that match the equipped itemId from PlayerSave,
        /// and disables all others in each slot. If no item is equipped for a slot,
        /// all objects from that slot will be deactivated.
        /// </summary>
        public void ApplyEquippedClothes()
        {
            foreach (var slot in objectsToActivate)
            {
                string slotId = slot.slotId;
                string equippedItemId = PlayerSave.GetSelectedClothes(slotId);

                foreach (var item in slot.items)
                {
                    bool shouldEnable = (!string.IsNullOrEmpty(equippedItemId) && item.itemId == equippedItemId);

                    foreach (var obj in item.Objects)
                    {
                        if (obj != null)
                            obj.SetActive(shouldEnable);
                    }
                }
            }
        }

        /// <summary>Cancels every LeanTween running on this GameObject.</summary>
        public void StopAllTweens()
        {
            LeanTween.cancel(gameObject);
            activeTween = null;
        }

        private void OnDisable() => KillTween();

        #endregion

        #region ░░ Public API ░░ -----------------------------------------------------------------

        public void PlayIdle() => Play(State.Idle);
        public void PlayHit() => Play(State.Hit);
        public void PlayHappy() => Play(State.Happy);
        public void PlayAngry() => Play(State.Angry);
        public void PlayEating() => Play(State.Eating);
        public void PlayJump()
        {
            Debug.Log($"[PetModel] PlayJump called. LeanTweens={playLeanTweens}, JumpInMinigame={playJumpInMinigame}");
            Play(State.Jump);
        }

        public void PlayAffection() => Play(State.Affection);
        public void PlaySad() => Play(State.Sad);
        public void PlayTired() => Play(State.Tired);

        #endregion

        #region ░░ Animation Dispatcher ░░ -------------------------------------------------------

        private void Play(State next)
        {
            if (current == next) return;

            KillTween();
            ResetPose();
            current = next;
            PlaySfx(next);

            if (playLeanTweens) PlayTween(next);
            if (playAnimationClips) PlayClip(next);
        }

        private void PlayTween(State s)
        {
            switch (s)
            {
                case State.Idle:
                    activeTween = LeanTween.scaleY(gameObject, startScale.y + breathingScaleAmp, breathingCycle / 2f)
                                          .setLoopPingPong()
                                          .setEaseInOutSine();
                    break;

                case State.Hit:
                    activeTween = LeanTween.moveLocalY(gameObject, startPos.y - hitBounce, hitDuration / 2f)
                                          .setEaseOutQuad()
                                          .setLoopPingPong(1)
                                          .setOnComplete(PlayIdle);
                    break;

                case State.Happy:
                    activeTween = LeanTween.moveLocalY(gameObject, startPos.y + happyBounce, happyDur / 2f)
                                          .setEaseOutQuad()
                                          .setLoopPingPong(happyLoops)
                                          .setOnComplete(PlayIdle);
                    break;

                case State.Angry:
                    activeTween = LeanTween.rotateAroundLocal(gameObject, Vector3.forward, angryShake, angryDur / 8f)
                                          .setLoopPingPong(8)
                                          .setOnComplete(() =>
                                          {
                                              transform.localRotation = startRot;
                                              PlayIdle();
                                          });
                    break;

                case State.Eating:
                    activeTween = LeanTween.scaleY(gameObject, startScale.y - eatScaleAmp, eatCycle / 2f)
                                          .setLoopPingPong(eatLoops)
                                          .setEaseInOutSine()
                                          .setOnComplete(PlayIdle);
                    break;

                case State.Jump:
                    activeTween = LeanTween.moveLocalY(gameObject, startPos.y + jumpHeight, jumpDur / 2f)
                                          .setEaseOutQuad()
                                          .setLoopPingPong(1)
                                          .setOnComplete(PlayIdle);
                    break;

                case State.Affection:
                    activeTween = LeanTween.scale(gameObject, startScale * (1 + affectionPunch), 0.25f)
                                          .setEasePunch()
                                          .setOnComplete(PlayIdle);
                    break;

                case State.Sad:
                    activeTween = LeanTween.moveLocalY(gameObject, startPos.y - sadDroop, 0.4f)
                                          .setEaseOutExpo()
                                          .setOnComplete(PlayIdle);
                    break;

                case State.Tired:
                    activeTween = LeanTween.rotateAroundLocal(gameObject, Vector3.forward, tiredWobble, 0.25f)
                                          .setLoopPingPong(3)
                                          .setOnComplete(() =>
                                          {
                                              transform.localRotation = startRot;
                                              PlayIdle();
                                          });
                    break;
            }
        }

        private void PlayClip(State s)
        {
            if (!clipAnimator) return;

            AnimationClip c = s switch
            {
                State.Idle => idleClip,
                State.Hit => hitClip,
                State.Happy => happyClip,
                State.Angry => angryClip,
                State.Eating => eatingClip,
                State.Jump => jumpClip,
                State.Affection => affectionClip,
                State.Sad => sadClip,
                State.Tired => tiredClip,
                _ => null
            };

            if (c)
            {
                clipAnimator.Play(c.name, 0, 0f);
                clipAnimator.Update(0f); 
                StartCoroutine(ReturnToIdleAfter(c.length));
            }
        }
        private IEnumerator ReturnToIdleAfter(float delay)
        {
            yield return new WaitForSeconds(delay);
            PlayIdle();
        }

        private IEnumerator ResetMoodExpression(float time)
        {
            yield return new WaitForSeconds(time);

            string currentMood = GameInstance.Instance != null ? GameInstance.Instance.GetCurrentPetMood() : null;
            if (!string.IsNullOrEmpty(currentMood))
                SetExpressions(currentMood);
            else
                SetExpressions();
        }

        private void KillTween()
        {
            if (activeTween != null)
                LeanTween.cancel(activeTween.uniqueId);
        }

        private void ResetPose()
        {
            transform.localScale = startScale;
            transform.localPosition = startPos;
            transform.localRotation = startRot;
        }

        private void PlaySfx(State s)
        {
            AudioClip c = s switch
            {
                State.Idle => idleClipSfx,
                State.Hit => hitClipSfx,
                State.Happy => happyClipSfx,
                State.Angry => angryClipSfx,
                State.Eating => eatClipSfx,
                State.Jump => jumpClipSfx,
                State.Affection => affectionClipSfx,
                State.Sad => sadClipSfx,
                State.Tired => tiredClipSfx,
                _ => null
            };

            if (c && AudioManager.Singleton)
                AudioManager.Singleton.PlayAudio(c);
        }

        #endregion

        #region ░░ Stat Decay System ░░ ---------------------------------------------------
      

        /// <summary>
        /// Applies missed decay/bonus while the player was offline and
        /// starts a real-time loop that runs every <see cref="PetRules.statUpdateInterval"/>.
        /// </summary>
        private void InitStatDecay()
        {
            ApplyOfflineDecay();
            if (statUpdater != null) StopCoroutine(statUpdater);
            statUpdater = StartCoroutine(StatDecayLoop());
        }

        /// <summary>
        /// Computes how many decay cycles elapsed since the last save and
        /// applies <see cref="StatRule.changeAmount"/> × cycles to each stat.
        /// </summary>
        private void ApplyOfflineDecay()
        {
            PetRules rules = GameInstance.Instance?.petRules;
            if (rules == null) return;

            // Read the last timestamp (UTC ticks) – default to “now” if none.
            long lastTicks = long.Parse(PlayerSave.GetLastTimestamp());
            DateTime lastUpdate = lastTicks > 0 ? new DateTime(lastTicks, DateTimeKind.Utc)
                                                : DateTime.UtcNow;

            double elapsed = (DateTime.UtcNow - lastUpdate).TotalSeconds;
            if (elapsed < rules.GetIntervalInSeconds()) return;

            int cycles = Mathf.FloorToInt((float)(elapsed / rules.GetIntervalInSeconds()));
            foreach (StatRule rule in rules.statDecay)
                ApplyStatDelta(rule.statId, rule.changeAmount * cycles);

            PlayerSave.SaveLastTimestamp(DateTime.UtcNow.AddSeconds(-elapsed % rules.statUpdateInterval));
        }

        /// <summary>Coroutine that modifies stats every configured interval.</summary>
        private IEnumerator StatDecayLoop()
        {
            PetRules rules = GameInstance.Instance?.petRules;
            if (rules == null) yield break;

            WaitForSeconds wait = new(rules.GetIntervalInSeconds());
            while (true)
            {
                foreach (StatRule rule in rules.statDecay)
                    ApplyStatDelta(rule.statId, rule.changeAmount);

                PlayerSave.SaveLastTimestamp(DateTime.UtcNow);
                yield return wait;
            }
        }

        /// <summary>
        /// Adds <paramref name="delta"/> to a stat, clamped between 0 and its
        /// maximum value defined in <see cref="PetData"/>.
        /// </summary>
        private void ApplyStatDelta(string statId, int delta)
        {
            int selectedPetId = PlayerSave.GetPet();
            int max = GameInstance.Instance.GetMaxStatValueById(selectedPetId,statId); 
            PlayerSave.SetStat(statId, delta, max);
        }      
        #endregion
    }
} 

/* ---------- EDITOR‑ONLY INSPECTOR ---------- */
#if UNITY_EDITOR

namespace PetCareGame
{
    /// <summary>
    /// Custom inspector for the <see cref="PetModel"/> component that allows
    /// designers to preview moods and animations directly in the editor.
    /// </summary>
    [CustomEditor(typeof(PetModel))]
    public class PetAnimationControllerEditor : UnityEditor.Editor
    {
        private SerializedProperty expressionsProp;
        private ReorderableList list;
        private GUIStyle header;

        private void OnEnable()
        {
            expressionsProp = serializedObject.FindProperty("expressions");
            InitList();
            header = new GUIStyle(UnityEditor.EditorStyles.boldLabel) { fontSize = 12 };
        }

        private void InitList()
        {
            list = new ReorderableList(serializedObject, expressionsProp, true, true, false, false)
            {
                drawHeaderCallback = r => UnityEditor.EditorGUI.LabelField(r, "Expressions (ID → Objects)")
            };

            list.drawElementCallback = (rect, idx, _, __) =>
            {
                SerializedProperty elem = expressionsProp.GetArrayElementAtIndex(idx);
                SerializedProperty id = elem.FindPropertyRelative("id");
                SerializedProperty objs = elem.FindPropertyRelative("objects");

                const float removeBtnWidth = 55;
                Rect idRect = new Rect(rect.x, rect.y + 2, rect.width - removeBtnWidth - 4, 16);
                Rect removeRect = new Rect(rect.x + rect.width - removeBtnWidth, rect.y + 2, removeBtnWidth, 16);

                UnityEditor.EditorGUI.PropertyField(idRect, id, GUIContent.none);
                if (GUI.Button(removeRect, "Remove"))
                {
                    expressionsProp.DeleteArrayElementAtIndex(idx);
                    serializedObject.ApplyModifiedProperties();
                    GUIUtility.ExitGUI();
                }

                rect.y += 20;
                UnityEditor.EditorGUI.PropertyField(
                    new Rect(rect.x, rect.y, rect.width, UnityEditor.EditorGUI.GetPropertyHeight(objs, true)),
                    objs, new GUIContent("Objects"), true
                );
            };

            list.elementHeightCallback = i =>
                22 + UnityEditor.EditorGUI.GetPropertyHeight(expressionsProp.GetArrayElementAtIndex(i).FindPropertyRelative("objects"), true) + 4;
        }

        public override void OnInspectorGUI()
        {
            serializedObject.Update();

            DrawBox("General Settings", () =>
            {
                DrawPropertiesExcluding(serializedObject, "m_Script", "expressions", "dirtLevels", "foamLevels");
            });

            DrawBox("Clean States", () =>
            {
                UnityEditor.EditorGUILayout.PropertyField(serializedObject.FindProperty("dirtLevels"), true);
                UnityEditor.EditorGUILayout.PropertyField(serializedObject.FindProperty("foamLevels"), true);
            });

            DrawFacialExpressions();

            if (Application.isPlaying)
                DrawRuntimePreview();

            serializedObject.ApplyModifiedProperties();
        }

        #region ░░ Inspector Helpers ░░ ----------------------------------------------------------

        private void DrawRuntimePreview()
        {
            PetModel c = (PetModel)target;
            string currentMood = GameInstance.Instance != null ? GameInstance.Instance.GetCurrentPetMood() : "";

            DrawBox("Mood Runtime Preview", () =>
            {
                if (Application.isPlaying)
                {
                    if (!string.IsNullOrEmpty(currentMood))
                        UnityEditor.EditorGUILayout.HelpBox($"Current Mood: {currentMood}", MessageType.Info);
                    else
                        UnityEditor.EditorGUILayout.HelpBox("No mood matched the rules.", MessageType.Warning);
                }
                else
                {
                    UnityEditor.EditorGUILayout.HelpBox("Enter Play Mode to preview mood‑based expressions.", MessageType.None);
                }
            });

            DrawBox("Animation Preview", () =>
            {
                DrawRow(c, "Idle", "Hit", "Happy", "Angry", "Eat");
                DrawRow(c, "Jump", "Affection", "Sad", "Tired");
            });
        }

        private void DrawFacialExpressions()
        {
            UnityEditor.EditorGUILayout.BeginVertical(UnityEditor.EditorStyles.helpBox);
            UnityEditor.EditorGUILayout.LabelField("Facial Expressions (Mood → Objects)", header);
            UnityEditor.EditorGUILayout.Space(4);

            for (int i = 0; i < expressionsProp.arraySize; i++)
            {
                SerializedProperty entry = expressionsProp.GetArrayElementAtIndex(i);
                SerializedProperty moodId = entry.FindPropertyRelative("id");
                SerializedProperty objects = entry.FindPropertyRelative("objects");

                UnityEditor.EditorGUILayout.BeginVertical(UnityEditor.EditorStyles.helpBox);

                UnityEditor.EditorGUILayout.BeginHorizontal();
                UnityEditor.EditorGUILayout.LabelField("Mood ID", GUILayout.Width(60));
                UnityEditor.EditorGUILayout.PropertyField(moodId, GUIContent.none);
                if (GUILayout.Button("Remove", GUILayout.Width(70)))
                {
                    expressionsProp.DeleteArrayElementAtIndex(i);
                    serializedObject.ApplyModifiedProperties();
                    GUIUtility.ExitGUI();
                }
                UnityEditor.EditorGUILayout.EndHorizontal();

                UnityEditor.EditorGUILayout.Space(2);
                UnityEditor.EditorGUILayout.PropertyField(objects, new GUIContent("Objects"), true);

                UnityEditor.EditorGUILayout.EndVertical();
                UnityEditor.EditorGUILayout.Space(3);
            }

            if (GUILayout.Button("+ Add New Expression", GUILayout.Height(28)))
            {
                expressionsProp.arraySize++;
                SerializedProperty newEntry = expressionsProp.GetArrayElementAtIndex(expressionsProp.arraySize - 1);
                newEntry.FindPropertyRelative("id").stringValue = "mood_id";
                newEntry.FindPropertyRelative("objects").ClearArray();
            }

            UnityEditor.EditorGUILayout.EndVertical();
            UnityEditor.EditorGUILayout.Space(6);
        }

        private void DrawRow(PetModel c, params string[] acts)
        {
            UnityEditor.EditorGUILayout.BeginHorizontal();
            foreach (string a in acts)
                if (GUILayout.Button(a))
                    typeof(PetModel).GetMethod("Play" + a).Invoke(c, null);
            UnityEditor.EditorGUILayout.EndHorizontal();
        }

        private void DrawBox(string title, System.Action body)
        {
            UnityEditor.EditorGUILayout.BeginVertical(UnityEditor.EditorStyles.helpBox);
            UnityEditor.EditorGUILayout.LabelField(title, header);
            UnityEditor.EditorGUILayout.Space(2);
            body.Invoke();
            UnityEditor.EditorGUILayout.EndVertical();
            UnityEditor.EditorGUILayout.Space(3);
        }

        #endregion
    }
}

#endif
