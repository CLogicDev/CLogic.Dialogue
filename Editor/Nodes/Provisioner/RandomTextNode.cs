using System;
using UnityEngine;
using Unity.GraphToolkit.Editor;
using System.Collections.Generic;
using CLogic.Dialogue.Provisioner;

#if HAS_LOCALIZATION
using Unity.Localization;
#endif

namespace CLogic.Dialogue.Editor
{
    [Serializable, UseWithGraph(typeof(DialogueEditorGraph)), Node("Basic", "AudioRandomContainer On Icon", "Random Text")]
    public class RandomTextNode : RuntimeProvisionerNode<string, RandomTextData>
    {
        public const string IN_OPTIONS = "Options";
        public const string IN_LOCALIZED_OPTIONS = "Localized Options";

        public const string OP_USE_LOCALIZATION = "Use Localization";

        public override void OnEnable()
        {
            DefaultColor = Color.coral;
            Tooltip = "Provides random text from a list of options";
        }

#if HAS_LOCALIZATION
        protected override void OnDefineOptions(IOptionDefinitionContext context) => context.AddOption<bool>(OP_USE_LOCALIZATION).Build();
#endif

        protected override void OnDefinePorts(IPortDefinitionContext context)
        {
#if HAS_LOCALIZATION
            if (UsesLocalization())
            {
                context.AddInputPort<Dictionary<LocalizedString, float>>(IN_LOCALIZED_OPTIONS).WithTooltip("List of localized string options with a probability weight").Build();
            }
            else
            {
                context.AddInputPort<Dictionary<string, float>>(IN_OPTIONS).WithTooltip("List of string options with a probability weight").Build();
            }
#else
            context.AddInputPort<Dictionary<string, float>>(IN_OPTIONS).WithTooltip("List of string options with a probability weight").Build();
#endif
            context.AddOutputPort<string>(IProvisionerNode.OUT_PROVISION).WithDisplayName("Text").Build();
        }

        public override void ProcessNodeCore(ref RandomTextData provisionData, DialogueGraph graph, Dictionary<IPort, int> portMap)
        {
#if HAS_LOCALIZATION
            provisionData.useLocalization = UsesLocalization();

            if (UsesLocalization())
            {
                provisionData.localizedOptions = IDialogueGraphNode.GetPortValue<Dictionary<LocalizedString, float>>(GetInputPortByName(IN_LOCALIZED_OPTIONS));
            }
            else
            {
                provisionData.options = IDialogueGraphNode.GetPortValue<Dictionary<string, float>>(GetInputPortByName(IN_OPTIONS));
            }
#else
            provisionData.options = IDialogueGraphNode.GetPortValue<Dictionary<string, float>>(GetInputPortByName(IN_OPTIONS));
#endif
        }

        public override void OnValidate(GraphLogger graphLogger)
        {
#if HAS_LOCALIZATION
            if (UsesLocalization())
            {
                ValidateOptions(IDialogueGraphNode.GetPortValue<Dictionary<LocalizedString, float>>(GetInputPortByName(IN_LOCALIZED_OPTIONS)), graphLogger);
            }
            else
            {
                ValidateOptions(IDialogueGraphNode.GetPortValue<Dictionary<string, float>>(GetInputPortByName(IN_OPTIONS)), graphLogger);
            }
#else
            ValidateOptions(IDialogueGraphNode.GetPortValue<Dictionary<string, float>>(GetInputPortByName(IN_OPTIONS)), graphLogger);
#endif
        }

        private void ValidateOptions<TKey>(Dictionary<TKey, float> options, GraphLogger graphLogger)
        {
            float totalProbability = 0f;

            foreach (var pair in options)
            {
                if (pair.Value < 0f)
                {
                    graphLogger.LogWarning($"Option '{pair.Key}' has a negative probability weight. This option will be ignored.", this);
                    continue;
                }

                totalProbability += pair.Value;
            }

            if (totalProbability <= 0f)
                graphLogger.LogWarning("Total probability weight of all options is zero. No text will be provided.", this);
        }

#if HAS_LOCALIZATION
        internal bool UsesLocalization() => GetNodeOptionByName(OP_USE_LOCALIZATION).TryGetValue(out bool useLocalization) && useLocalization;
#endif
    }
}
