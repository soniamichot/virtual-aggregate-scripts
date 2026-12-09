using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using MathNet.Numerics.Distributions;
using MathNet.Numerics.Random;
using MathNet.Numerics;
using System.IO;
using System;
/*Rock.cs 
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

public class rockGeneratorSimpleCompleto : MonoBehaviour
{
    public int resolucion = 5;
    public float gridSize = 1;
    public float bolitaSize = 0.1f;
    public float esfericidad = 5;
    public int noiseStep = 6; // Pasos d ruido. Cantidad de veces que se repite el proceso de añadir ruido.
    public float firstIntensityRandom = 3f;
    public float restoRadio;
    public float intensidad = 2;


    public Material material;
    public float[,,] matriz3DAleatoria;
    public float[,,] matriz3D;
    public float[,,] matrizMezclada;

    bool encendido;
    float centro;
    Vector3 centroPosition;

    public GameObject prefab3DTextAleatoria;
    public GameObject prefab3DTextMatriz3D;
    public GameObject prefabMatrizMezclada;

    PadreRockGenerator padreRockGeneratorComponent;

    [Header("Axis values")]
    [Range(0.00001f, 1f)]
    public float MagnitudeShapeX = 1f;
    [Range(0.00001f, 1f)]
    public float MagnitudeShapeZ = 1f;
    [Range(0.00001f, 1f)]
    public float MagnitudeShapeY = 1f;


    // Use this for initialization
    void Start()
    {
        //Metondo: inizializar()
        encendido = true;
        matriz3DAleatoria = new float[resolucion, resolucion, resolucion];
        matriz3D = new float[resolucion, resolucion, resolucion];
        matrizMezclada = new float[resolucion, resolucion, resolucion];

        centro = Mathf.Floor((resolucion) * 0.5f); //centro de un bloque o piedra = distancia entre voxel x resolucion/2. Un numero entero.
        Debug.Log("center vale " + centro);
        centroPosition = Vector3.one * centro;

        MezclaDeMatrices();
        Triangular();

        //MEtodo
        MeshCollider meshc = gameObject.AddComponent(typeof(MeshCollider)) as MeshCollider; // se le añade collider a la roca
        meshc.sharedMesh = null; // sombreado?
        GetComponent<MeshFilter>().mesh.RecalculateBounds();
        GetComponent<MeshFilter>().mesh.RecalculateNormals(); //

        GetComponent<MeshFilter>().sharedMesh.RecalculateNormals();
        GetComponent<MeshFilter>().sharedMesh.RecalculateBounds();
        meshc.sharedMesh = GetComponent<MeshFilter>().sharedMesh; // Give it your mesh here.

        Physics.defaultContactOffset = 0.000000001f;
        Physics.defaultSolverIterations = 10;
        Physics.defaultSolverVelocityIterations = 1;
    }

    float evaluarAleatorio(float x, float y, float z)
    {
        int EntX = Mathf.FloorToInt(x); // FloorToInt Devuelve el mayor entero que sea menor o igual que su argumento numérico (float en este caso
        int EntY = Mathf.FloorToInt(y);//x es el pasoX, y FloorToInt redondea esa valor.
        int EntZ = Mathf.FloorToInt(z);//coge la parte entera!!!

        float DecX = x - EntX;//sería lo mismo que pasoX-EntX. o 0-EntX. Para coger un trozo de un cuadrado
        float DecY = y - EntY;//sería lo mismo que pasoY-EntY. o 0-EntY. coge los decimales!!
        float DecZ = z - EntZ;//sería lo mismo que pasoZ-EntZ. o 0-En

        //Interpolación en X con el siguiente aleatorio
        float interpXA = matriz3DAleatoria[EntX, EntY, EntZ];//voxel actuale en X
        float interpXB = matriz3DAleatoria[EntX + 1, EntY, EntZ];//voxel siguiente en X
        float interpXF = Mathf.Lerp(interpXA, interpXB, DecX);//Se hace una interpolación lineal

        //Interpolación en Y con el siguiente aleatorio
        float interpYA = matriz3DAleatoria[EntX, EntY, EntZ];
        float interpYB = matriz3DAleatoria[EntX, EntY + 1, EntZ];
        float interpYF = Mathf.Lerp(interpYA, interpYB, DecY);

        //Interpolación en Z con el siguiente aleatorio
        float interpZA = matriz3DAleatoria[EntX, EntY, EntZ];
        float interpZB = matriz3DAleatoria[EntX, EntY, EntZ + 1];
        float interpZF = Mathf.Lerp(interpZA, interpZB, DecZ);

        return (interpZF + interpYF + interpXF) / 3f;//la media de los 3 valores, 
    }

    void MezclaDeMatrices()
    {
        //seria el antiguo void llenarAleatorio
        for (int X = 0; X < resolucion; X++)
        {
            for (int Y = 0; Y < resolucion; Y++)
            {
                for (int Z = 0; Z < resolucion; Z++)
                {

                    matriz3DAleatoria[X, Y, Z] = (float)Math.Round(UnityEngine.Random.Range(-firstIntensityRandom, firstIntensityRandom), 1);
        
                }
            }
        }

        //seria el antigua void LlenarMatriz3D *****POR PASOS*****

        for (int X = 0; X < resolucion; X++)//x va a valer todos los valores de indice de la matriz de cero a resolucion. Para saber la posicion de los vovel en la matriz Como están los 3 bucles anidados se repite
                                            //para cada uno de los cubos de la matriz de densidad
        {
            for (int Y = 0; Y < resolucion; Y++)
            {
                for (int Z = 0; Z < resolucion; Z++)
                {
                    //3,2,1,0,-1,-2,-3
                    //Distancia en Voxels del voxel actual al central
                    float disx = (centro - X) * MagnitudeShapeX;//Distancia X al centro de la esfera (o bloque de celdas. Basada en la escala de las x, q va en función de la Weibull
                    float disy = (centro - Y) * MagnitudeShapeY;//Distancia Y al centro. Voxel actual por la escala = punto que equivale al centro del voxel.
                    float disz = (centro - Z) * MagnitudeShapeY;//Distancia Z al centro

                    float distanceBlockCenterToVoxel = Vector3.Distance(Vector3.zero, new Vector3(disx, disy, disz)) * gridSize;//Centro del bloque hasta centro del voxel multiplicado por la distancia en metros

                    Debug.Log("distanceBlockCentreToVoxel vale " + distanceBlockCenterToVoxel);
                    float radioEnMetros = (gridSize * resolucion / 2) - restoRadio;//gridSize*1.25 es para hacer el radio mas pequeño

                    matriz3D[X, Y, Z] = (float)Math.Round((-(radioEnMetros - gridSize) + distanceBlockCenterToVoxel) * esfericidad, 4);
                    //esfericidad hace que los numeros positivos sean mas grandes (de un 30 pasa a un 40, o de -30 a un -40), lo  

                    //GameObject text3D = Instantiate(prefab3DTextMatriz3D, new Vector3(X * gridSize, Y * gridSize, Z * gridSize), UnityEngine.Quaternion.identity);
                    //text3D.GetComponent<TextMesh>().text = matriz3D[X, Y, Z].ToString();
                    //seria el antiguo void Mezcla de matrices

                }
            }
        }

        float paso = 1f;
        for (int pasos = 0; pasos < noiseStep; pasos++)
        {

            float pasox = 0;
            float pasoy = 0;
            float pasoz = 0;

            for (int X = 0; X < resolucion; X++)//x va a valer todos los valores de indice de la matriz de cero a resolucion. Para saber la posicion de los vovel en la matriz Como están los 3 bucles anidados se repite
                                                //para cada uno de los cubos de la matriz de densidad
            {
                for (int Y = 0; Y < resolucion; Y++)
                {
                    for (int Z = 0; Z < resolucion; Z++)
                    {

                        matrizMezclada[X, Y, Z] = (float)Math.Round(matriz3D[X, Y, Z] + evaluarAleatorio (pasox, pasoy, pasoz)* intensidad, 3);

                        //GameObject text3D = Instantiate(prefab3DTextMatriz3D, new Vector3(X * gridSize, Y * gridSize, Z * gridSize), UnityEngine.Quaternion.identity);
                        //text3D.GetComponent<TextMesh>().text = matriz3D[X, Y, Z].ToString();
                        //seria el antiguo void Mezcla de matrices
                        pasoz = pasoz + paso;
                    }
                    pasoz = 0;
                    pasoy += paso;
                }
                pasoy = 0;
                pasox += paso;
            }
        }
        paso *= 0.55f;
    }
    

    // Update is called once per frame
    void Update () {
		
	}

    void Triangular()
    {
        gameObject.AddComponent<MeshFilter>();
        gameObject.AddComponent<MeshRenderer>();
        Mesh mesh = GetComponent<MeshFilter>().mesh;

        GetComponent<MeshRenderer>().material = material;

        ArrayList ALVertices = new ArrayList(); //Lista de los vértices que hay en cada voxel (máximo 15 en cada voxel, 3V x 5 triangulos)
        ArrayList ALTriangles = new ArrayList();// lista de triangulos, sirve para mejorar el GS?? (Método 2 del word chapter1?)
        ALVertices.Clear();
        ALTriangles.Clear();//Borrar los buffers de los vé

        //**************** A PARTIR DE AQUÍ ES LA TRIANGULACIÓN DE MC****************************
        float[] cellVertex = new float[8];
        int actualtriangle = 0;
        padreRockGeneratorComponent = GetComponent<PadreRockGenerator>();


        for (int X = 0; X < (resolucion - 1); X++)
        {
            for (int Y = 0; Y < (resolucion - 1); Y++)
            {
                for (int Z = 0; Z < (resolucion - 1); Z++)
                {

                    //Creamos la CELDA (a partir de los centros de los voxel)

                    //los valores centrales de los voxeles son los nodos del enrejado !!

                    //los inputs del marching cube son los voxeles. Son los centros de cada voxel, para luego sacar los nodos (los'vértices de cada celda del cubo del enrejado)  del enrejado  


                    {
                        cellVertex[0] = matrizMezclada[X + 0, Y + 0, Z + 0]; //convierte cada centro de voxel en un nodo del enrejado = vértices de cada celda.
                        cellVertex[1] = matrizMezclada[X + 1, Y + 0, Z + 0];
                        cellVertex[2] = matrizMezclada[X + 1, Y + 1, Z + 0];
                        cellVertex[3] = matrizMezclada[X + 0, Y + 1, Z + 0];
                        cellVertex[4] = matrizMezclada[X + 0, Y + 0, Z + 1];
                        cellVertex[5] = matrizMezclada[X + 1, Y + 0, Z + 1];
                        cellVertex[6] = matrizMezclada[X + 1, Y + 1, Z + 1];
                        cellVertex[7] = matrizMezclada[X + 0, Y + 1, Z + 1];

                        //Debug.Log("ceelV vale " + cellVertex[5]);
                    }


                    //Determine which cube is in front of us (actually the index in the table)
                    //los nodos pueden tener valor  de densidadd positivo bit=0 o negativo bit=1. cada voxel tiene un valor float de densidad
                    //el indice de los vertices son 8 bit ????
                    //valores temporales son los valores centrales (su densidad) de un voxel.si es mayor que cero
                    // vtable index son los bit concatenados de 0 a 255 y sabemos que triangulos generar buscando en la tabla de casos grande
                    int VtableIndex = 0;
                    if (cellVertex[0] > 0) { VtableIndex |= 1; }
                    if (cellVertex[1] > 0) { VtableIndex |= 2; }
                    if (cellVertex[2] > 0) { VtableIndex |= 4; }
                    if (cellVertex[3] > 0) { VtableIndex |= 8; }
                    if (cellVertex[4] > 0) { VtableIndex |= 16; }
                    if (cellVertex[5] > 0) { VtableIndex |= 32; }
                    if (cellVertex[6] > 0) { VtableIndex |= 64; }
                    if (cellVertex[7] > 0) { VtableIndex |= 128; }

                    //El operador |= se usa if you want to store 8 binary states in a single byte for example to be used in a network viewed envir
                    if ((VtableIndex > 0) && (VtableIndex < 255))
                    {
                        int iterations = 0;
                        //desde este for hasta  float v2 = VertexPositions[nIndex0, 2] * (1 - t) + VertexPositions[nIndex1, 2] * t; 
                        //es para buscar en las tablas

                        // Cantidad de triangulos que habrá: CubeTriangles[VtableIndex, cTriangles]
                        for (int cTriangles = 0; padreRockGeneratorComponent.CubeTriangles[VtableIndex, cTriangles] >= 0; cTriangles += 3)
                        {
                            iterations++;// iteracion de los vertices generados para crear triangulos para saber en que posicion se encuentra (donde la densidad es igual a 0 a los largo
                                         // de las aristas (superficie))
                                         // PARA SABer en que posicion están los vertices de cada caso de poligonizacion MC

                            for (int ci = 0; ci < 3; ci++) //CI = CUBE INDEX
                            {
                                int nEdge = padreRockGeneratorComponent.CubeTriangles[VtableIndex, cTriangles + ci];
                                int nIndex0 = padreRockGeneratorComponent.EdgesTable[nEdge, 0];
                                int nIndex1 = padreRockGeneratorComponent.EdgesTable[nEdge, 1];

                                float t = (0 - cellVertex[nIndex0]) / (cellVertex[nIndex1] - cellVertex[nIndex0]);

                                float v0 = padreRockGeneratorComponent.VertexPositions[nIndex0, 0] * (1 - t) + padreRockGeneratorComponent.VertexPositions[nIndex1, 0] * t;
                                float v1 = padreRockGeneratorComponent.VertexPositions[nIndex0, 1] * (1 - t) + padreRockGeneratorComponent.VertexPositions[nIndex1, 1] * t;
                                float v2 = padreRockGeneratorComponent.VertexPositions[nIndex0, 2] * (1 - t) + padreRockGeneratorComponent.VertexPositions[nIndex1, 2] * t;



                                //como MC devuelve la distancia entre 0 y 1 de los vértices de cada triángulo, lo multiplico por la distancia qeu yo quiero en metros.
                                //Son los ejes de cada triangulo multiplicado por una distancia en metros. Se agrandan los triangulos sin que pierdan su forma.
                                //x mas vo para que no salgan todos desde el origen.
                                v0 = (X + v0) * gridSize;
                                v1 = (Y + v1) * gridSize;
                                v2 = (Z + v2) * gridSize;



                                ALVertices.Add(new Vector3(v0 - centro, v1 - centro, v2 - centro));

                            }

                            ALTriangles.Add(actualtriangle);
                            ALTriangles.Add(actualtriangle + 1);
                            ALTriangles.Add(actualtriangle + 2);
                            actualtriangle += 3;

                        }

                    }


                }

            }

        }


        //TrimToSize: this method can be used to minimize a collection's memory overhead if no new elements will be added to the collection.
        ALVertices.TrimToSize();
        ALTriangles.TrimToSize();
        Vector3[] tempVert = (Vector3[])ALVertices.ToArray(typeof(Vector3));
        int[] tempTriangles = (int[])ALTriangles.ToArray(typeof(int));

        //   Debug.Log(actualtriangle);
        Debug.Log("Vertex " + tempVert);
        //   Debug.Log("Index " + ALTriangles.Capacity);

        mesh.Clear();

        mesh.vertices = tempVert;
        mesh.triangles = tempTriangles;
        mesh.RecalculateBounds();
        mesh.RecalculateNormals();

    }

    private void OnDrawGizmos()
    {
        if (encendido)
        {
            for (int x = 0; x < resolucion; x++)
            {
                for (int y = 0; y < resolucion; y++)
                {
                    for (int z = 0; z < resolucion; z++)
                    {
                        float valor = 0;

                        valor = matrizMezclada[x, y, z];


                        Gizmos.color = new Color(valor, valor, valor);
                        Gizmos.DrawSphere(new Vector3(x * gridSize, y * gridSize, z * gridSize) - centroPosition, bolitaSize);

                        Gizmos.color = new Color(((float)x / (float)resolucion), ((float)y / (float)resolucion), ((float)z / (float)resolucion), 1f / (float)resolucion);
                        Gizmos.DrawCube(new Vector3(x * gridSize, y * gridSize, z * gridSize) - centroPosition, Vector3.one * gridSize);
                    }
                }
            }

        }
    }
}
