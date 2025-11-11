using UnityEngine;

namespace SoraTheProtector.Setup
{




    [RequireComponent(typeof(Camera))]
    public class CameraSortingSetup : MonoBehaviour
    {
        private void Awake()
        {
            Camera cam = GetComponent<Camera>();
            
            if (cam != null)
            {

                cam.transparencySortMode = TransparencySortMode.CustomAxis;
                

                cam.transparencySortAxis = new Vector3(0, 1, 0);
                

            }
        }
    }
}
