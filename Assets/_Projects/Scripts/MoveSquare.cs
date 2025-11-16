using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class MoveSquare : MonoBehaviour
{
    [SerializeField] float speed;
    [SerializeField] float maxDistance;
    Rigidbody2D _rb;
    private Vector2 startPosition = new Vector2(1, 1);
    private float lengthVettInitial;
    // Start is called before the first frame update
    void Start()
    {

        if (_rb == null)
        {
            _rb = GetComponent<Rigidbody2D>();
        }

        lengthVettInitial = Mathf.Sqrt(Vector2.SqrMagnitude(startPosition));
        Debug.Log("Lunghezza calcolata a mano: " + (lengthVettInitial));
        _rb.position = startPosition;

    }

    // Update is called once per frame
    void Update()
    {

    }

    void FixedUpdate()
    {
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");
        Vector2 vector = new Vector2(h, v);
        //Normalizzazione Vettore Posizione
        float sqrLenght = Vector2.SqrMagnitude(vector);
        if (sqrLenght > 1)
        {
            vector = vector / Mathf.Sqrt(sqrLenght);
        }
        _rb.gravityScale = 0;
        //Check distanza tra _rb.position e maxDistance
        //Determiniamo le distanze dei due vettori singolarmente

        float lengthVettActual = Mathf.Sqrt(Vector2.SqrMagnitude(_rb.position));

        Debug.Log("Lunghezza calcolata a mano: " + (Mathf.Abs(lengthVettInitial - lengthVettActual)));
        Debug.Log("Lunghezza calcolata col vector2: " + Vector2.Distance(_rb.position, startPosition));

        if (Mathf.Abs(lengthVettInitial - lengthVettActual) < maxDistance)
        {
            _rb.MovePosition(_rb.position + vector * (speed * Time.deltaTime));
        }
        else
        { _rb.MovePosition(startPosition + vector * (speed * Time.deltaTime)); }

    }
}
