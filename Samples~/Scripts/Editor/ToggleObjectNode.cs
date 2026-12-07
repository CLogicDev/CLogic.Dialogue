using System;
using CLogic.Dialogue.Editor;
using Unity.GraphToolkit.Editor;
using System.Collections.Generic;

namespace CLogic.Dialogue.Samples.Editor
{
    [Serializable, UseWithContext(typeof(ActionNode)), Node("Events", "", "Toggle Object")]
    public class ToggleObjectNode : DialogueBlockNode<ToggleObjectData>
    {
        public const string IN_OBJECT_ID = "ObjectID";
        public const string IN_ACTIVE_STATE = "ActiveState";

        // You can setup node tooltips, colors, and other properties OnEnable.
        public override void OnEnable() => Tooltip = "Toggles the active state of a GameObject";

        // Create the ports for the node
        protected override void OnDefinePorts(IPortDefinitionContext context)
        {
            context.AddInputPort<string>(IN_OBJECT_ID).Build();
            context.AddInputPort<bool>(IN_ACTIVE_STATE).Build();
        }

        // Provide the data from the node to be processed at runtime
        public override ToggleObjectData ProcessNodeAsset(DialogueGraph graph, Dictionary<IPort, int> portmap) => new()
        {
            objectID = GetPortValue<string>(GetInputPortByName(IN_OBJECT_ID)),
            isActive = GetPortValue<bool>(GetInputPortByName(IN_ACTIVE_STATE))
        };
    }
}
