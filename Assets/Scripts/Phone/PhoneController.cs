using UnityEngine;

namespace CorruptState.Phone
{
    public enum PhoneApp
    {
        Home,
        Contacts,
        Messages,
        Transport,
        Tasks,
        Social,
        Banking
    }

    public sealed class PhoneController : MonoBehaviour
    {
        [SerializeField] private bool poweredOn = true;
        [SerializeField] private PhoneApp activeApp = PhoneApp.Home;
        public bool PoweredOn => poweredOn;
        public PhoneApp ActiveApp => activeApp;

        public void TogglePower()
        {
            poweredOn = !poweredOn;
            if (!poweredOn) activeApp = PhoneApp.Home;
        }

        public bool OpenApp(PhoneApp app)
        {
            if (!poweredOn || !System.Enum.IsDefined(typeof(PhoneApp), app)) return false;
            activeApp = app;
            return true;
        }

        public void ReturnHome()
        {
            if (poweredOn) activeApp = PhoneApp.Home;
        }
    }
}