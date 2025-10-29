using SpaceShooter;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.PlayerLoop;

public class FollowCamera : MonoBehaviour
{

   private SpaceShip m_Target;

    [SerializeField] private float m_InterpolationLinear;

    [SerializeField] private float m_InterpolationAngular;

    [SerializeField] private float m_CameraZOffset;

    [SerializeField] private float m_OffsetX = 0f; // Смещение по X
    [SerializeField] private float m_OffsetY = 0f; // Смещение по Y (отрицательное = вниз)

    



    private void FixedUpdate()
    {
        if (m_Target == null) return;

        Vector2 camPos = transform.position;
        Vector2 targetPos = (Vector2)m_Target.transform.position + new Vector2(m_OffsetX, m_OffsetY);
        Vector2 newCamPos = Vector2.Lerp(camPos, targetPos, m_InterpolationLinear * Time.deltaTime);
        transform.position = new Vector3(newCamPos.x, newCamPos.y, m_CameraZOffset);

        if (m_InterpolationAngular > 0)
        {
            transform.rotation = Quaternion.Slerp(transform.rotation, m_Target.transform.rotation,
                m_InterpolationAngular * Time.deltaTime);
        }
    }

    public void SetTarget(SpaceShip m_Ship)
    {
        m_Target = m_Ship;
    }
}
