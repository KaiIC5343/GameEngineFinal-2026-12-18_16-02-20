using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField] float PlayerSpeed = 500f;


    private void Update()
    {
        if (Input.GetKey(KeyCode.D))
        {
            transform.Translate(PlayerSpeed * Time.deltaTime, 0, 0);
        }

        if (Input.GetKey(KeyCode.A))
        {
            transform.Translate(-PlayerSpeed * Time.deltaTime, 0, 0);
        }
    }
}
