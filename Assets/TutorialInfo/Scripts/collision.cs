using UnityEngine;

public class CollisionManager : MonoBehaviour 
{
    // Creamos una variable para guardar el Animator y no tener que buscarlo cada vez
    private Animator animCorazon;

    void Start()
    {
        // Al empezar, buscamos el Animator en los objetos hijos (el corazón)
        animCorazon = GetComponentInChildren<Animator>();
        
        // Si no lo encuentra, nos avisará en la consola para corregirlo
        if (animCorazon == null)
        {
            Debug.LogError("¡Cuidado! No encontré un Animator en los hijos de " + gameObject.name);
        }
    }

    public void OnCollisionEnter2D(Collision2D coll) 
    {
        // Esto confirma en consola que el choque funciona
        Debug.Log("¡Detección! Toco a: " + coll.gameObject.name); 
        
        // Si tocamos al pato rosa y el Animator existe
        if (coll.gameObject.name == "pato1" && animCorazon != null) 
        {
            // Activamos la animación usando el parámetro del video
            animCorazon.SetBool("isBubbling", true); 
        }
    }

    public void OnCollisionExit2D(Collision2D coll)
    {
        // Al separarse de pato1, apagamos los corazones
        if (coll.gameObject.name == "pato1" && animCorazon != null) 
        {
            animCorazon.SetBool("isBubbling", false);
        }
    }
}