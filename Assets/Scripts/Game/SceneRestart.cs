using UnityEngine.SceneManagement;

namespace ALS.Game
{
    public static class SceneRestart
    {
        public static void Reload()
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }
}
