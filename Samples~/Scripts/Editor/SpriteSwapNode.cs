using System;
using UnityEngine;
using CLogic.Dialogue.Editor;
using Unity.GraphToolkit.Editor;
using System.Collections.Generic;

namespace CLogic.Dialogue.Samples.Editor
{
    [Serializable, UseWithContext(typeof(ActionNode)), Node("Events", "", "Sprite Swap")]
    public class SpriteSwapNode : DialogueBlockNode<SpriteSwapData>
    {
        public const string IN_OBJECT_ID = "ObjectID";
        public const string IN_SPRITE = "Sprite";

        // You can setup node tooltips, colors, and other properties OnEnable.
        public override void OnEnable() => Tooltip = "Swaps the sprite of a UI Image";

        // Create the ports for the node
        protected override void OnDefinePorts(IPortDefinitionContext context)
        {
            context.AddInputPort<string>(IN_OBJECT_ID).Build();
            context.AddInputPort<Sprite>(IN_SPRITE).Build();
        }

        // Provide the data from the node to be processed at runtime
        public override SpriteSwapData ProcessNodeAsset(DialogueGraph graph, Dictionary<IPort, int> portmap) => new()
        {
            objectID = GetPortValue<string>(GetInputPortByName(IN_OBJECT_ID)),
            sprite = GetPortValue<Sprite>(GetInputPortByName(IN_SPRITE))
        };
    }
}
