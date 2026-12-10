using System;
using System.Linq;
using UnityEngine;
using System.Collections.Generic;
using Random = UnityEngine.Random;

#if HAS_LOCALIZATION
using Unity.Localization;
#endif

namespace CLogic.Dialogue.Provisioner
{
    [Serializable]
    public class RandomTextData : ProvisionerData
    {
#if HAS_LOCALIZATION
        public bool useLocalization;

        [SerializeField] public Dictionary<LocalizedString, float> localizedOptions;
#endif
        [SerializeField] public Dictionary<string, float> options;
    }

    public class RandomTextProvisioner : DialogueProvisioner<RandomTextData, string>
    {
        public override bool SupportsCaching => false;

        protected override string CreateProvisionedData(RandomTextData nodeData)
        {
#if HAS_LOCALIZATION
            return nodeData.useLocalization ? GetRandomText(nodeData.localizedOptions, (key) => key.GetLocalizedString()) : GetRandomText(nodeData.options, (key) => key);
#else
            return GetRandomText(nodeData.options, (key) => key);
#endif
        }

        private string GetRandomText<TKey>(Dictionary<TKey, float> options, Func<TKey, string> selector)
        {
            float totalProbability = 0f;

            foreach (var pair in options)
            {
                if (pair.Value < 0f)
                    continue;

                totalProbability += pair.Value;
            }

            if (totalProbability <= 0f)
                return string.Empty;

            float randomPoint = Random.value * totalProbability;

            foreach (var pair in options)
            {
                if (pair.Value < 0f)
                    continue;

                randomPoint -= pair.Value;

                if (randomPoint < 0f)
                    return selector(pair.Key);
            }

            return selector(options.Last((pair) => pair.Value >= 0f).Key);
        }
    }
}
