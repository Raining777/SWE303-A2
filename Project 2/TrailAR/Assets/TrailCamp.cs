using UnityEngine;
public class TrailCamp : MonoBehaviour{
Transform rotor;
Material Paint(string hex){Color c;ColorUtility.TryParseHtmlString("#"+hex,out c);var mat=new Material(Shader.Find("Standard"));mat.color=c;mat.SetFloat("_Glossiness",.08f);return mat;}
GameObject Part(string n,PrimitiveType shape,Vector3 p,Vector3 scale,string hex){var o=GameObject.CreatePrimitive(shape);o.name=n;o.transform.SetParent(transform,false);o.transform.localPosition=p;o.transform.localScale=scale;o.GetComponent<Renderer>().sharedMaterial=Paint(hex);return o;}
void Box(string n,float x,float y,float z,float w,float h,float d,string col,float angle=0){Part(n,PrimitiveType.Cube,new Vector3(x,y,z),new Vector3(w,h,d),col).transform.localRotation=Quaternion.Euler(0,0,angle);}
void Cone(float x,float y,float z,float r,float h,string col){
var go=new GameObject("Fir canopy",typeof(MeshFilter),typeof(MeshRenderer));go.transform.SetParent(transform,false);go.transform.localPosition=new Vector3(x,y,z);
Vector3[] vs=new Vector3[48];int[] ts=new int[48];for(int i=0;i<8;i++){float a=i*Mathf.PI/4,b=(i+1)*Mathf.PI/4;int k=i*6;vs[k]=new Vector3(r*Mathf.Cos(a),0,r*Mathf.Sin(a));vs[k+1]=Vector3.up*h;vs[k+2]=new Vector3(r*Mathf.Cos(b),0,r*Mathf.Sin(b));vs[k+3]=vs[k];vs[k+4]=vs[k+2];vs[k+5]=Vector3.zero;}
for(int i=0;i<48;i++)ts[i]=i;var mesh=new Mesh();mesh.vertices=vs;mesh.triangles=ts;mesh.RecalculateNormals();go.GetComponent<MeshFilter>().sharedMesh=mesh;go.GetComponent<Renderer>().sharedMaterial=Paint(col);}
void Tree(float x,float z,float h){Box("Bark",x,.08f,z,.023f,.11f,.023f,"59392D");Cone(x,.09f,z,h*.30f,h*.58f,"17554A");Cone(x,.09f+h*.24f,z,h*.23f,h*.51f,"338462");Cone(x,.09f+h*.47f,z,h*.16f,h*.42f,"78B85D");}
void Start(){
Box("Island",0,.018f,0,.84f,.036f,.46f,"704632");Box("Meadow",0,.045f,0,.845f,.023f,.465f,"97B55E");
Tree(-.31f,.11f,.36f);Tree(-.21f,.15f,.27f);Tree(.29f,.13f,.3f);Tree(-.335f,-.105f,.19f);Tree(.36f,-.05f,.18f);
Box("Cabin",-.065f,.13f,.041f,.236f,.15f,.21f,"BE6041");
for(int i=0;i<9;i++)Box("Gable",-.065f,.203f+i*.011f,.041f,.232f-i*.025f,.012f,.205f,"BF6941");
Box("Roof",-.135f,.257f,.04f,.195f,.019f,.258f,"234052",38);Box("Roof",.005f,.257f,.04f,.195f,.019f,.258f,"30566A",-38);
Box("Door",-.084f,.111f,-.067f,.055f,.107f,.012f,"502F28");Box("Window",-.006f,.14f,-.07f,.048f,.047f,.01f,"FFDE75");
for(int i=0;i<4;i++)Box("Path",-.085f+i*.009f,.059f,-.097f-.037f*i,.061f,.006f,.03f,"F3D1A5");
Box("Tower",.204f,.19f,-.069f,.033f,.27f,.034f,"F6EAD5");
rotor=new GameObject("Wind rotor").transform;rotor.SetParent(transform,false);rotor.localPosition=new Vector3(.204f,.312f,-.099f);
for(int j=0;j<4;j++){var b=Part("Blade",PrimitiveType.Cube,Vector3.zero,new Vector3(.026f,.102f,.008f),j%2==0?"FF8549":"FFE5A0");b.transform.SetParent(rotor,false);b.transform.localRotation=Quaternion.Euler(0,0,j*90);b.transform.localPosition=b.transform.localRotation*Vector3.up*.066f;}
Part("Hub",PrimitiveType.Sphere,new Vector3(.204f,.312f,-.11f),Vector3.one*.033f,"4B3228");
}
void Update(){if(rotor)rotor.Rotate(0,0,Time.deltaTime*64);}
}
