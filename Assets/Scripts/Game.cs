using UnityEngine;

public class Game : MonoBehaviour {

    public GameObject chesspiece;
    
    public Transform p00;

    void Start() {
        //estudiar que es el quaternion no todavia
        Instantiate(chesspiece, new Vector3(0, 0, 0), Quaternion.identity);
    }
}
