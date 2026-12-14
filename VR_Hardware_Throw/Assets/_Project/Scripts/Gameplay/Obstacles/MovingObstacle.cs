using UnityEngine;

namespace VRThrow.Gameplay.Obstacles
{
    /// <summary>
    /// Misca un obstacol dus-intors intre pozitia initiala si pozitia initiala + offset.
    /// Foloseste un Rigidbody kinematic mutat in FixedUpdate, ca fizica sa vada obstacolul
    /// ca pe un corp in miscare (coliziuni corecte, impuls transmis obiectelor aruncate).
    /// Offset-ul e in spatiul local al parintelui, deci urmeaza layout-ul nivelului.
    /// </summary>
    [RequireComponent(typeof(Rigidbody))]
    public class MovingObstacle : MonoBehaviour
    {
        [Tooltip("Deplasarea maxima fata de pozitia initiala, in spatiul local al parintelui.")]
        [SerializeField] private Vector3 localOffset = new Vector3(3f, 0f, 0f);

        [Tooltip("Viteza in metri pe secunda.")]
        [SerializeField, Min(0.01f)] private float speed = 2f;

        [Tooltip("Decalaj in secunde, ca mai multe obstacole sa nu se miste sincron.")]
        [SerializeField] private float startDelay;

        [Tooltip("Incetineste usor la capete.")]
        [SerializeField] private bool smoothEnds = true;

        private Rigidbody body;
        private Vector3 startLocalPosition;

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

        private void Start()
        {
            startLocalPosition = transform.localPosition;
        }

        private void FixedUpdate()
        {
            float length = localOffset.magnitude;
            if (length < 0.001f)
            {
                return;
            }

            // Timpul pentru o traversare = length / speed, deci viteza reala e in m/s.
            float factor = Mathf.PingPong((Time.fixedTime + startDelay) * speed / length, 1f);
            if (smoothEnds)
            {
                factor = Mathf.SmoothStep(0f, 1f, factor);
            }

            Vector3 localTarget = startLocalPosition + localOffset * factor;
            body.MovePosition(ToWorld(localTarget));
        }

        private Vector3 ToWorld(Vector3 localPosition)
        {
            return transform.parent != null
                ? transform.parent.TransformPoint(localPosition)
                : localPosition;
        }

        private void OnDrawGizmosSelected()
        {
            // Traseul se vede in Scene view si fara Play.
            Vector3 start = Application.isPlaying ? startLocalPosition : transform.localPosition;
            Gizmos.color = Color.yellow;
            Gizmos.DrawLine(ToWorld(start), ToWorld(start + localOffset));
        }
    }
}