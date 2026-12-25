using UnityEngine;
using CorruptState.Economy;

namespace CorruptState.Jobs
{
    public sealed class JobAssignment : MonoBehaviour
    {
        [SerializeField] private JobDefinition currentJob;
        [SerializeField] private Wallet wallet;
        public JobDefinition CurrentJob => currentJob;

        private void Awake()
        {
            if (wallet == null) wallet = GetComponent<Wallet>();
        }

        public bool Assign(JobDefinition job)
        {
            if (job == null || string.IsNullOrWhiteSpace(job.JobId)) return false;
            currentJob = job;
            return true;
        }

        public bool CompleteShift(int completedTasks)
        {
            if (currentJob == null || completedTasks <= 0 || wallet == null) return false;
            long reward = (long)currentJob.BasePay * completedTasks;
            if (reward <= 0) return false;
            wallet.Credit(reward);
            return true;
        }
    }
}