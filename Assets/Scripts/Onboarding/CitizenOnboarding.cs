using System.Collections.Generic;
using UnityEngine;

namespace CorruptState.Onboarding
{
    public sealed class CitizenOnboarding : MonoBehaviour
    {
        [SerializeField] private List<OnboardingStepDefinition> steps = new List<OnboardingStepDefinition>();
        [SerializeField] private int currentStep;
        [SerializeField] private bool drivingLicense;
        [SerializeField] private bool academyCertificate;

        public int CurrentStep => currentStep;
        public int StepCount => steps.Count;
        public OnboardingStepDefinition ActiveStep =>
            currentStep >= 0 && currentStep < steps.Count ? steps[currentStep] : null;
        public bool IsComplete => steps.Count > 0 && currentStep >= steps.Count;

        public void SetDrivingLicense(bool value) => drivingLicense = value;
        public void SetAcademyCertificate(bool value) => academyCertificate = value;

        public bool CompleteCurrentStep()
        {
            OnboardingStepDefinition step = ActiveStep;
            if (step == null) return false;
            if (step.RequiresDrivingLicense && !drivingLicense) return false;
            if (step.RequiresAcademyCertificate && !academyCertificate) return false;
            currentStep++;
            return true;
        }
    }
}