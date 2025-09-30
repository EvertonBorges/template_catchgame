using UnityEngine;

public class SpawnerItem : MonoBehaviour
{

    public GameObject _prefab;

    public float _rangerX;
    public float _frequency;
    public float _yPosition;

    private bool _gameover = false;

    void Start()
    {
        InvokeRepeating("Spawn", 0f, _frequency);
    }

    private void Spawn()
    {
        if (!_gameover)
        {
            float x = Random.Range(-_rangerX, _rangerX);
            Vector3 position = new Vector3(x, _yPosition, 0f);

            Instantiate(_prefab, position, Quaternion.identity);
        }
    }

    public void GameOver()
    {
        _gameover = true;
    }
    
}
