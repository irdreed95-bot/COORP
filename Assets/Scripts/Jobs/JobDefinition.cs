using UnityEngine;

namespace CorruptState.Jobs
{
    [CreateAssetMenu(menuName = "CORRUPT STATE/Job", fileName = "Job_")]
    public sealed class JobDefinition : ScriptableObject
    {
        [SerializeField] private string jobId;
        [SerializeField] private string displayName;
        [SerializeField, Min(0)] private int basePay;
        [SerializeField, TextArea] private string description;

        public string JobId => jobId;
        public string DisplayName => displayName;
        public int BasePay => basePay;
        public string Description => description;
    }
}