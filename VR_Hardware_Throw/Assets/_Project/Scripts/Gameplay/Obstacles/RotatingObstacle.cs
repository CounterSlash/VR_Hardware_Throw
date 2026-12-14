using UnityEngine;

namespace VRThrow.Gameplay.Obstacles
{
    /// <summary>
    /// Roteste continuu un obstacol in jurul unei axe locale.
    /// Foloseste un Rigidbody kinematic mutat in FixedUpdate, ca fizica sa vada
    /// obstacolul ca pe un corp in miscare (coliziuni corecte, impuls transmis serverului).
    /// </summary>
    [RequireComponent(typeof(Rigidbody))]
    public class RotatingObstacle : MonoBehaviour
    {
        [Tooltip("Axa de rotatie, in spatiul local al obiectului (ex. Y pentru o elice orizontala).")]
        [SerializeField] private Vector3 localAxis = Vector3.up;

        [Tooltip("Viteza in grade pe secunda. Valoarea negativa inverseaza sensul.")]
        [SerializeField] private float degreesPerSecond = 90f;

        private Rigidbody body;

        private void Reset()
        {
            // Valori implicite potrivite cand adaugi componenta in editor.
            Rigidbody rb = GetComponent<Rigidbody>();
            rb.isKinematic = true;
            rb.useGravity = false;
            rb.interpolation = RigidbodyInterpolation.Interpolate;
        }

        private void Awake()
        {
            body = GetComponent<Rigidbody>();
            body.isKinematic = true;
        }

        private void FixedUpdate()
        {
            if (localAxis.sqrMagnitude < 0.0001f)
            {
                return;
            }

            // Inmultirea la dreapta aplica rotatia in jurul axei LOCALE, nu a celei globale.
            Quaternion step = Quaternion.AngleAxis(degreesPerSecond * Time.fixedDeltaTime, localAxis.normalized);
            body.MoveRotation(body.rotation * step);
        }
    }
}