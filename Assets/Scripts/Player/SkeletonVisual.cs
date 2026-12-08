using UnityEngine;
[DisallowMultipleComponent]
public class SkeletonVisual : MonoBehaviour {
    Transform leftLeg,rightLeg,leftArm,rightArm,body;
    Material bone,dark,glow;
    Vector3 last;
    float phase;
    Material Mat(Color c) { var s=Shader.Find("Universal Render Pipeline/Lit"); if(!s) s=Shader.Find("Standard"); var m=new Material(s); m.color=c; return m; }
    Transform Joint(string n,Transform p,Vector3 pos) { var g=new GameObject(n); g.transform.SetParent(p,false); g.transform.localPosition=pos; return g.transform; }
    void Shape(PrimitiveType type,Transform p,Vector3 pos,Vector3 scale,Material m, float z=0) { var g=GameObject.CreatePrimitive(type); g.transform.SetParent(p,false); g.transform.localPosition=pos; g.transform.localScale=scale; g.transform.localRotation=Quaternion.Euler(0,0,z); Destroy(g.GetComponent<Collider>()); g.GetComponent<Renderer>().sharedMaterial=m; }
    void Start() {
        bone=Mat(new Color(.88f,.84f,.72f)); dark=Mat(new Color(.13f,.08f,.23f)); glow=Mat(new Color(.7f,.25f,1f));
        if(glow.HasProperty("_EmissionColor")){glow.EnableKeyword("_EMISSION");glow.SetColor("_EmissionColor",new Color(.7f,.15f,1f)*2);}
        body=Joint("Skeleton Body",transform,Vector3.zero);
        Shape(PrimitiveType.Sphere,body,new Vector3(0,1.66f,0),new Vector3(.66f,.62f,.57f),bone);
        Shape(PrimitiveType.Cube,body,new Vector3(0,1.43f,.12f),new Vector3(.36f,.18f,.34f),bone);
        for(int i=-1;i<=1;i+=2){Shape(PrimitiveType.Sphere,body,new Vector3(i*.15f,1.69f,.25f),new Vector3(.19f,.22f,.12f),dark);Shape(PrimitiveType.Sphere,body,new Vector3(i*.15f,1.69f,.31f),new Vector3(.09f,.12f,.045f),glow);}
        Shape(PrimitiveType.Capsule,body,new Vector3(0,1.04f,0),new Vector3(.14f,.28f,.14f),bone);
        for(int j=0;j<3;j++) Shape(PrimitiveType.Sphere,body,new Vector3(0,1.04f+j*.11f,0),new Vector3(.43f-j*.035f,.09f,.28f),bone);
        Shape(PrimitiveType.Sphere,body,new Vector3(0,.82f,0),new Vector3(.36f,.23f,.25f),dark);
        Shape(PrimitiveType.Cube,body,new Vector3(0,1.02f,-.19f),new Vector3(.48f,.65f,.06f),dark);
        leftLeg=Limb(-1,false);rightLeg=Limb(1,false);leftArm=Limb(-1,true);rightArm=Limb(1,true);last=transform.position;
    }
    Transform Limb(int side,bool arm){var p=Joint(arm?"Arm":"Leg",body,new Vector3(side*(arm?.30f:.13f),arm?1.27f:.78f,0));float len=arm?.45f:.65f;Shape(PrimitiveType.Capsule,p,new Vector3(0,-len*.25f,0),new Vector3(.12f,len*.25f,.12f),bone);Shape(PrimitiveType.Sphere,p,new Vector3(0,-len*.5f,0),Vector3.one*.15f,bone);Shape(PrimitiveType.Capsule,p,new Vector3(0,-len*.75f,0),new Vector3(.10f,len*.25f,.10f),bone);Shape(PrimitiveType.Sphere,p,new Vector3(0,-len,.05f),new Vector3(.17f,.14f,.24f),arm?bone:dark);return p;}
    void LateUpdate(){if(!body)return;var d=transform.position-last;last=transform.position;d.y=0;float speed=d.magnitude/Mathf.Max(Time.deltaTime,.001f);phase+=Time.deltaTime*Mathf.Min(speed*3,15);float swing=Mathf.Sin(phase)*Mathf.Min(speed*9,45);leftLeg.localRotation=Quaternion.Euler(swing,0,0);rightLeg.localRotation=Quaternion.Euler(-swing,0,0);leftArm.localRotation=Quaternion.Euler(-swing*.5f,0,-12);rightArm.localRotation=Quaternion.Euler(-65,0,12);}
    void OnDestroy(){if(bone)Destroy(bone);if(dark)Destroy(dark);if(glow)Destroy(glow);}
}
