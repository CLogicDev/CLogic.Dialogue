#if HAS_LOCALIZATION
using System;
using UnityEngine;
using Unity.Localization;

namespace CLogic.Dialogue.Provisioner
{
    [Serializable]
    public class LocalizedTextData : ProvisionerData
    {
        [SerializeField] public LocalizedString localizedString;
    }

    public class LocalizedTextProvisioner : DialogueProvisioner<LocalizedTextData, string>
    {
        public override bool SupportsCaching => false;

        protected override string CreateProvisionedData(LocalizedTextData nodeData) => nodeData.localizedString.GetLocalizedString();
    }
}
#endif
