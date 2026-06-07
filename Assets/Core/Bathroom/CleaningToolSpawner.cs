using UnityEngine;

namespace PetCareGame
{
    /// <summary>
    /// Keeps track of the single active cleaning tool so it can be destroyed
    /// when changing scenes or selecting another tool.
    /// </summary>
    public static class CleaningToolSpawner
    {
        /// <summary>Reference to the current instantiated tool.</summary>
        public static GameObject CurrentTool;

        /// <summary>Call this when leaving the bath scene.</summary>
        public static void DisposeTool()
        {
            if (CurrentTool) Object.Destroy(CurrentTool);
            CurrentTool = null;
        }
    }
}
