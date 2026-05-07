using System;
using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.Rendering.DebugUI;
using UnityEngine.Windows;

public class ScriptMovimientoJugador : MonoBehaviour
{
    [SerializeField]private float velocidad=0.5f;
    private Vector2 movimientoImput;
    private Rigidbody2D rigidbody2;
    private float entradaHorizontal;
    [SerializeField]private Animator animator1;
    [SerializeField] private SpriteRenderer spriteRenderer;
    private const string VelocidadX = "Velocidad";
    [SerializeField] private float fuerzaSalto = 5f;
    [SerializeField] private Transform controladorSuelo;
    [SerializeField] private Vector2 dimensionesCaja = new Vector2(0.5f, 0.1f);
    [SerializeField] private LayerMask capasSalto;

    public void OnMovimiento(InputValue inputValue)
    {
        movimientoImput = inputValue.Get<Vector2>();
        entradaHorizontal = movimientoImput.x;
    }

    public void OnSaltar(InputValue inputValue)
    {
        if (inputValue.isPressed)
        {
            rigidbody2.linearVelocity = new Vector2(
                rigidbody2.linearVelocity.x,
                fuerzaSalto
            );
        }
    }

    private void Awake()
    {
        rigidbody2 = GetComponent<Rigidbody2D>();
       
    }

    private void FixedUpdate()
    {
        ControlarMovimientoHorizontal(); 
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        ControlarAnimaciones();
    }

    private void ControlarMovimientoHorizontal()
    {
        float velocidadObjetivo = entradaHorizontal * velocidad;

        rigidbody2.linearVelocity = new Vector2(
            Mathf.Lerp(rigidbody2.linearVelocity.x, velocidadObjetivo, 0.2f),
            rigidbody2.linearVelocity.y
        );


        if (entradaHorizontal > 0)
            spriteRenderer.flipX = false;
        else if (entradaHorizontal < 0)
            spriteRenderer.flipX = true;
    }

    private void ControlarAnimaciones()
    {
        animator1.SetFloat(VelocidadX, Mathf.Abs(rigidbody2.linearVelocity.x));
    }

    


}
