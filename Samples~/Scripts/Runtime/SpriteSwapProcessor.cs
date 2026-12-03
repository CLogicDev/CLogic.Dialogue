using System;
using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

namespace CLogic.Dialogue.Samples
{
    [Serializable]
    public class SpriteSwapData : BlockNodeData // Create the data for the node, used to pass information from the graph to the runtime
    {
        public string objectID;
        public Sprite sprite;
    }

    public class SpriteSwapProcessor : DialogueProcessor<SpriteSwapData>
    {
        [SerializeField] private Dictionary<string, Image> spriteMap;

        // This executes the logic of the node at runtime
        protected override void ProcessNode(SpriteSwapData nodeData, DialogueDirector director) => spriteMap[nodeData.objectID].sprite = nodeData.sprite;
    }
}
