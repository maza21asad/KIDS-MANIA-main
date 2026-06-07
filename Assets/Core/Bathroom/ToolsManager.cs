using UnityEngine;
using UnityEngine.UI;

namespace PetCareGame
{
    public class ToolsManager : MonoBehaviour
    {
        #region Inspector -------------------------------------------------------

        [Header("Containers")]
        public RectTransform toolContainer;
        public Transform vfxContainer;  
        public RectTransform ActionZone;

        [Header("Progress Bars")]
        public Slider soapBar;
        public Slider spongeBar;
        public Slider showerBar;

        [Header("EXP")]
        public int expWhenComplete = 20;

        [Header("Feedback Objects (already in the scene)")]
        public GameObject soapStepVfxObj;     // activated at 100 %
        public GameObject spongeStepVfxObj;   // activated at 100 %
        public GameObject finalVfxObj;        // activated at 100 % shower

        [Header("Audio Clips")]
        public AudioClip stepCompleteSfx;
        public AudioClip finalCompleteSfx;

        #endregion

        /* -------------------------------------------------------------------- */
        public static ToolsManager Instance { get; private set; }

        private float soapProg, spongeProg, showerProg;
        private bool soapDone, spongeDone;
        private enum Phase { Soap, Sponge, Shower, Done }
        private Phase phase = Phase.Soap;
        private PetModel petModel;
        private int statHygiene;


        #region Unity Lifecycle -------------------------------------------------

        private void Awake()
        {
            if (Instance == null) Instance = this;
            else { Destroy(gameObject); return; }
        }
        private void OnEnable() => ResetSession();
        private void OnDisable() => CleaningToolSpawner.DisposeTool();

        #endregion

        public void ResetSession()
        {
            soapProg = spongeProg = showerProg = 0f;
            soapDone = spongeDone = false;
            phase = Phase.Soap;
            petModel = UIMainMenu.Instance?.GetPetModel();
            statHygiene = PlayerSave.GetStat("Hygiene");

            HideAllSliders();
            UpdateUI();
            UpdatePetVisuals();

            /* guarantee feedback objs are off */
            if (soapStepVfxObj) soapStepVfxObj.SetActive(false);
            if (spongeStepVfxObj) spongeStepVfxObj.SetActive(false);
            if (finalVfxObj) finalVfxObj.SetActive(false);
        }

        #region Tool Spawner ----------------------------------------------------

        public void SpawnTool(GameObject prefab)
        {
            if (!prefab || !toolContainer) return;

            CleaningToolSpawner.DisposeTool();
            CleaningToolSpawner.CurrentTool =
                Instantiate(prefab, toolContainer);

            if (CleaningToolSpawner.CurrentTool.TryGetComponent(
                    out RectTransform rt))
                rt.anchoredPosition = Vector2.zero;

            ShowSlider(CleaningToolSpawner.CurrentTool
                       .GetComponent<CleaningToolController>().toolType);
        }

        public void OnToolDestroyed() => HideAllSliders();

        #endregion

        #region Progress / Sequence --------------------------------------------

        public void AddProgress(CleaningToolType tool, float delta)
        {
            if (phase == Phase.Done) return;

            switch (tool)
            {
                case CleaningToolType.Soap when phase == Phase.Soap:
                    soapProg = Mathf.Clamp01(soapProg + delta);
                    if (!soapDone && soapProg >= 1f)
                    {
                        soapDone = true;
                        StepCompleteFeedback(soapStepVfxObj);
                        phase = Phase.Sponge;
                    }
                    break;

                case CleaningToolType.Sponge when phase == Phase.Sponge:
                    spongeProg = Mathf.Clamp01(spongeProg + delta);
                    if (!spongeDone && spongeProg >= 1f)
                    {
                        spongeDone = true;
                        StepCompleteFeedback(spongeStepVfxObj);
                        phase = Phase.Shower;
                    }
                    break;

                case CleaningToolType.Shower when phase == Phase.Shower:
                    showerProg = Mathf.Clamp01(showerProg + delta);
                    if (showerProg >= 1f) CompleteCleaning();
                    break;
            }

            UpdateUI();
            UpdatePetVisuals();
        }

        private void StepCompleteFeedback(GameObject obj)
        {
            AudioManager.Singleton?.PlayAudio(stepCompleteSfx, "vfx");
            if (obj) obj.SetActive(true);
        }

        private void CompleteCleaning()
        {
            phase = Phase.Done;
            UpdatePetVisuals();
            int selectedPet = PlayerSave.GetPet();
            PetData _petData = GameInstance.Instance.GetPetDataById(selectedPet);
            PlayerSave.SetStat("Hygiene", _petData.petStats.Hygiene, _petData.petStats.Hygiene);
            PlayerSave.AddExp(expWhenComplete);
            AudioManager.Singleton?.PlayAudio(finalCompleteSfx, "vfx");

            if (finalVfxObj) finalVfxObj.SetActive(true);
        }

        #endregion

        #region Sliders ---------------------------------------------------------

        private void ShowSlider(CleaningToolType t)
        {
            HideAllSliders();
            GetSlider(t)?.gameObject.SetActive(true);
        }

        private void HideAllSliders()
        {
            soapBar.gameObject.SetActive(false);
            spongeBar.gameObject.SetActive(false);
            showerBar.gameObject.SetActive(false);
        }

        private Slider GetSlider(CleaningToolType t) => t switch
        {
            CleaningToolType.Soap => soapBar,
            CleaningToolType.Sponge => spongeBar,
            CleaningToolType.Shower => showerBar,
            _ => null
        };

        private void UpdateUI()
        {
            soapBar.value = soapProg;
            spongeBar.value = spongeProg;
            showerBar.value = showerProg;
        }

        #endregion

        #region Pet Visuals -----------------------------------------------------

        private void UpdatePetVisuals()
        {
            if (!petModel) return;

            if (phase == Phase.Done)
            {
                foreach (var g in petModel.dirtLevels) if (g) g.SetActive(false);
                foreach (var g in petModel.foamLevels) if (g) g.SetActive(false);
                return;
            }

            int totalDirt = petModel.dirtLevels.Length;
            int totalFoam = petModel.foamLevels.Length;

            float hygienePercent = Mathf.Clamp01(statHygiene / 100f);
            int maxDirtToShow = hygienePercent > 0.8f ? 0 : Mathf.CeilToInt((1f - hygienePercent) * totalDirt);

            for (int i = 0; i < totalDirt; i++)
            {
                if (petModel.dirtLevels[i])
                    petModel.dirtLevels[i].SetActive(i < maxDirtToShow);
            }

            int foamToShow = Mathf.CeilToInt(soapProg * totalFoam);
            for (int i = 0; i < totalFoam; i++)
            {
                if (petModel.foamLevels[i])
                    petModel.foamLevels[i].SetActive(i < foamToShow);
            }

            int dirtToHide = Mathf.FloorToInt(spongeProg * totalDirt);
            for (int i = 0; i < dirtToHide; i++)
            {
                int reverseIndex = totalDirt - 1 - i;
                if (reverseIndex >= 0 && reverseIndex < totalDirt && petModel.dirtLevels[reverseIndex])
                    petModel.dirtLevels[reverseIndex].SetActive(false);
            }

            int foamToHide = Mathf.FloorToInt(showerProg * totalFoam);
            for (int i = 0; i < foamToHide; i++)
            {
                int reverseIndex = totalFoam - 1 - i;
                if (reverseIndex >= 0 && reverseIndex < totalFoam && petModel.foamLevels[reverseIndex])
                    petModel.foamLevels[reverseIndex].SetActive(false);
            }
        }


        #endregion
    }

    public enum CleaningToolType { Soap, Sponge, Shower }
}
