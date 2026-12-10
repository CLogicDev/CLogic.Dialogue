#if HAS_LOCALIZATION
using System;
using UnityEngine;
using Unity.Localization;
using Unity.GraphToolkit.Editor;
using System.Collections.Generic;
using CLogic.Dialogue.Provisioner;

namespace CLogic.Dialogue.Editor
{
    [Serializable, UseWithGraph(typeof(DialogueEditorGraph)), Node("Basic", "BuildSettings.WebGL On", "Localized Text")]
    public class LocalizedText : RuntimeProvisionerNode<string, LocalizedTextData>
    {
        public const string IN_LOCALIZED_STRING = "Localized String";

        public override void OnEnable()
        {
            DefaultColor = Color.yellowNice;
            Tooltip = "Provides a localized text";
        }

        protected override void OnDefinePorts(IPortDefinitionContext context)
        {
            context.AddInputPort<LocalizedString>(IN_LOCALIZED_STRING).WithTooltip("The localized string").Build();
            context.AddOutputPort<string>(IProvisionerNode.OUT_PROVISION).WithDisplayName("Localized Text").Build();
        }

        public override void ProcessNodeCore(ref LocalizedTextData provisionData, DialogueGraph graph, Dictionary<IPort, int> portMap)
        {
            provisionData.localizedString = IDialogueGraphNode.GetPortValue<LocalizedString>(GetInputPortByName(IN_LOCALIZED_STRING));
        }
    }
}
#endif
