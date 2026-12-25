using UnityEngine;

namespace CorruptState.Onboarding
{
    [CreateAssetMenu(menuName = "CORRUPT STATE/Onboarding Step", fileName = "OnboardingStep_")]
    public sealed class OnboardingStepDefinition : ScriptableObject
    {
        [SerializeField] private string stepId;
        [SerializeField] private string title;
        [SerializeField, TextArea] private string instructions;
        [SerializeField] private bool requiresDrivingLicense;
        [SerializeField] private bool requiresAcademyCertificate;

        public string StepId => stepId;
        public string Title => title;
        public string Instructions => instructions;
        public bool RequiresDrivingLicense => requiresDrivingLicense;
        public bool RequiresAcademyCertificate => requiresAcademyCertificate;
    }
}