using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Obydzennik
{
    public sealed class Bootstrap : MonoBehaviour
    {
        [SerializeField, Min(0f)] private float delay = 1f;
        [SerializeField] private string menuScene = "MainMenu";

        private IEnumerator Start()
        {
            yield return new WaitForSeconds(delay);
            if (GameManager.Instance != null) GameManager.Instance.OpenMenu();
            else SceneManager.LoadScene(menuScene);
        }
    }
}
