using System;
using UnityEngine;
using System.Collections.Generic;

namespace CLogic.Dialogue.Samples
{
    [Serializable]
    public class ToggleObjectData : BlockNodeData // Create the data for the node, used to pass information from the graph to the runtime
    {
        public string objectID;
        public bool isActive;
    }

    public class ToggleObjectProcessor : DialogueProcessor<ToggleObjectData>
    {
        [SerializeField] private Dictionary<string, GameObject> objectMap;

        // This executes the logic of the node at runtime
        protected override void ProcessNode(ToggleObjectData nodeData, DialogueDirector director) => objectMap[nodeData.objectID].SetActive(nodeData.isActive);
    }
}
