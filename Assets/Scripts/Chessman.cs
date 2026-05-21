using UnityEngine;

public class Chessman : MonoBehaviour
{

    //Referencias
    public GameObject controller;
    public GameObject movePlate;

    //Positions 
    private int xBoard = -1;
    private int yBoard = -1; 

    //Variable para el el seguimiento del mov de las blancas o negras
    private string player = "white";

    //Referencias para todos los sprites que puede ser la pieza
    public Sprite black_queen, black_knight, black_bishop, black_king, black_rook, black_pawn;
    public Sprite white_queen, white_knight, white_bishop, white_king, white_rook, white_pawn;

}
