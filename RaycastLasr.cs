using System.Collections;
using System.Collections.Generic;
using UnityEngine;
*  
 * This file is part of: 
 *  "Virtual stone creation and assembly whit realistic shape and phisics interactions.", 2017-2018
 *  
 * It's an investigation from Sonia Michot.
 * 
 * Author:  Sonia Michot and Santiago Dopazo 
 
    Free software: you can redistribute it and/or modify
    it under the terms of the GNU General Public License as published by
    the Free Software Foundation, either version 3 of the License, or
    (at your option) any later version.

    Virtual stone creation is distributed in the hope that it will be useful,
    but WITHOUT ANY WARRANTY; without even the implied warranty of
    MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
    GNU General Public License for more details.

    You should have received a copy of the GNU General Public License
    along with Sonia Michot.  If not, see <https://www.gnu.org/licenses/>.
*/


public class RaycastLasr : MonoBehaviour
{

    public Transform cuboTransform;
    Vector3[] posicionesLineasEscaneoCircular; //guarda punto impacto raycas circular, laser-borde del cubo
    Vector3[] posicionesLineasEscaneoLineal;//Guarda punto de impacto del raycast, exterior del cubo (perpendicular+vector3.up) hasta borde cubo 
    Vector3[] perpendicular; //Guardamos los puntos del segmento del eje (moveToward)del punto mas izquierda y mas derecha
    public int cantidadLineas = 12; //Resolucion escaneo circular
    public int cantidadPerpendiculares = 12;//resolucion escaneo lineal
    Vector3 puntoMasIzquierda; // NO LAS INICIALIZAMOS A CERO, porque los puntos de impacto pueden estar a la izquierda o a la derecha de cero.
    Vector3 puntoMasDerecha;

    //Tarea para despues de vacaciones: Escanear en eje Z para obtener punto más alto y más bajo

    // Use this for initialization
    void Start()
    {
        //Inicializar los array de vector3 a un tamaño determinado.
        posicionesLineasEscaneoCircular = new Vector3[cantidadLineas];
        perpendicular = new Vector3[cantidadPerpendiculares];//puntos sobre la linea (los segmentos)
        posicionesLineasEscaneoLineal = new Vector3[cantidadPerpendiculares]; //punto de impacto raycast desde arriba hasta borde cubo

        EscaneoCircular();
        CalculoPerimetro();
        EscaneoLineal();

        //eJEMPLO DONDE EL PRIMER ELEMENTO ES CONSIDERADO EL MAYOR Y EL MENOR, ANTES DE SEGUIR COMPARÁNDOLO
        //5,6,8,2,9
        //may=5
        //min =5


    }

    // Update is called once per frame
    void Update()
    {
        //ESCANEO CIRCULAR

        
        for (int i = 0; i < cantidadLineas; i++)
        {
            Debug.DrawLine(posicionesLineasEscaneoCircular[i], cuboTransform.position); // dibujo de lineas de escaneo circular (area del proyecto)
            if (i < cantidadLineas - 1)
            {
                Debug.DrawLine(posicionesLineasEscaneoCircular[i], posicionesLineasEscaneoCircular[i + 1]); //dibujo del perimetro
            }

        }
        Debug.DrawLine(posicionesLineasEscaneoCircular[0], posicionesLineasEscaneoCircular[cantidadLineas - 1]); //ultimo segmento del perimetro, hay que ponerlo a manor porque numero de array no coincide con numero lineas
        

        //ESCANEO LINEAL
        Debug.DrawLine(puntoMasDerecha, puntoMasIzquierda, Color.blue);// EJE MAYOR o menor  FERET

        for (int i = 0; i < cantidadPerpendiculares; i++)
        {
            Debug.DrawLine(perpendicular[i], perpendicular[i] + Vector3.up, Color.green);
            //Debug.DrawLine(perpendicular[i] + Vector3.up, posicionesLineasEscaneoLineal[i], Color.black);
           

        }

        //Tsk2: dibujar perpendiculares hacia arriba(y) en cada punto del array del perdicular, de 1m de largo. 
    }

    void EscaneoCircular()
    {
        float grados = 360 / (float)cantidadLineas;


        for (int i = 0; i < cantidadLineas; i++)
        {
            RaycastHit hit;//es una variable (u objeto) tipo raycasthit a la que llamamos hit
            if (Physics.Raycast(transform.position, cuboTransform.position - transform.position, out hit) == true)//cuboTransform.position - transform.position s la dirccion dl vector (destino menos origen)
            {
                posicionesLineasEscaneoCircular[i] = hit.point;//aqui guardamos en el array la info del impacto: con hit.point guardamos la posicion que es lo que nos interesa ahora.
                
                //posicionesLineas [i]= transform.position; //en lugar de guardar la posicion del objeto, como en script laser, tenemos que guardar la posicion del impacto
                //ahora guardamos los puntos mas a la derecha y mas a la izquierda del cubo.
                if (i == 0)
                {
                    puntoMasIzquierda = posicionesLineasEscaneoCircular[0];
                    puntoMasDerecha = posicionesLineasEscaneoCircular[0];
                }
                else
                {
                    if (posicionesLineasEscaneoCircular[i].x < puntoMasIzquierda.x)
                    {
                        puntoMasIzquierda = posicionesLineasEscaneoCircular[i];
                    }

                    if (posicionesLineasEscaneoCircular[i].x > puntoMasDerecha.x)
                    {
                        puntoMasDerecha = posicionesLineasEscaneoCircular[i];
                    }
                }
            }


            transform.RotateAround(cuboTransform.position, Vector3.up, grados);
            Debug.Log("l hit" + i + "sta n" + posicionesLineasEscaneoCircular[i]);
        }
    }
    void CalculoPerimetro()
    {
        // SACAR LA MAGNITUD DEL PERÍMETRO
        float sumaPerimetroTotal = 0;
        for (int i = 0; i < cantidadLineas - 1; i++)

        {
            Vector3 segmento = posicionesLineasEscaneoCircular[i + 1] - posicionesLineasEscaneoCircular[i];//para sacar un vector de otros dos es vector destino- vector origen. Dentro del bucle para que lo haga con todos
            sumaPerimetroTotal += segmento.magnitude;
        }

        Vector3 ultimoSegmento = posicionesLineasEscaneoCircular[cantidadLineas - 1] - posicionesLineasEscaneoCircular[0];

        sumaPerimetroTotal += ultimoSegmento.magnitude;// . magnitude porque no le posdemos sumar a un float un vector3, sino su magnitude.

        print(" el perímetro es " + sumaPerimetroTotal);
        print("el punto mas a la izquierda es " + puntoMasIzquierda);

    }
    void EscaneoLineal()

    {
        //******PRIMERA PARTAE******
        //Primer paso del escaneo lineal es: con los puntos sacados del escameo circular encontrar los puntos mas a la izqd y derecha.
        //hacemos un moveToward para que vaya recorriendo a segmentos el eje entre punto mas a izquierda y mas a derecha, para luego tirar perpendiculares hacia arriba

        Vector3 eje = puntoMasDerecha - puntoMasIzquierda;
        float tamanoSegmento = eje.magnitude / (float)cantidadPerpendiculares;
        Vector3 puntoQueSeMueve = puntoMasIzquierda;

        for (int i = 0; i < cantidadPerpendiculares; i++)

        {
            puntoQueSeMueve = Vector3.MoveTowards(puntoQueSeMueve, puntoMasDerecha, tamanoSegmento);
     
            perpendicular[i] = puntoQueSeMueve;
            //************2º PARTE*****
            //Una vez sacadas el array de puntos del segmento, el cual sirve para dibujar perpendiculares hacia arriba en este caso, en el update
            //las lineas verdes dibujadas en update solo para comprobar que el punto de origen de raycast es correcto (solo visual)
            //tenemos el punto de origen desde el cual lanzamos el raycast.
            RaycastHit hit;
            if (Physics.Raycast(perpendicular[i] + Vector3.up, -Vector3.up, out hit))
            {
                posicionesLineasEscaneoLineal[i] = hit.point;
            }

        }


    }

    void OnDrawGizmos()
    {

        Gizmos.DrawWireSphere(puntoMasDerecha, 0.1f);
        Gizmos.DrawWireSphere(puntoMasIzquierda, 0.1f);

        //Task1: Spherita wired en cada punto de perpendicular. nuevo for!

        /*for (int x = 0; x < cantidadPerpendiculares; x++) 
		{

			Gizmos.DrawWireSphere (perpendicular [x], 0.1f); //las variables perpendicula y cantidadPerpendicular están definidas ocmo variables globales, podemos las podemos usar aqui
		}*/


    }
}
