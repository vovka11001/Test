using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerView : MonoBehaviour
{
    private const float FlatDirectionHeight = 0f;
    private const float MinLookSqrDistance = 0.0001f;

    [SerializeField] private CharacterController _characterController;

    public Vector3 Position => transform.position;

    public void Move(Vector3 displacement)
    {
        _characterController.Move(displacement);
    }

    public void LookAt(Vector3 point)
    {
        Vector3 direction = point - transform.position;
        direction.y = FlatDirectionHeight;

        if (direction.sqrMagnitude > MinLookSqrDistance)
            transform.rotation = Quaternion.LookRotation(direction);
    }
}
