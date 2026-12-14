using UnityEngine;
[DisallowMultipleComponent]
public class SkeletonVisual : MonoBehaviour {
    Transform body,leftLeg,rightLeg,leftArm,rightArm; Material bone,dark,glow; Vector3 last; float phase;
    Material Mat(Color c){var shader=Shader.Find("Universal Render Pipeline/Lit");if(!shader)shader=Shader.Find("Standard");var m=new Material(shader);m.color=c;return m;}
    Transform Joint(string n,Transform p,Vector3 pos){var g=new GameObject(n);g.transform.SetParent(p,false);g.transform.localPosition=pos;return g.transform;}
    void Shape(PrimitiveType t,Transform p,Vector3 pos,Vector3 scale,Material m){var g=GameObject.CreatePrimitive(t);g.transform.SetParent(p,false);g.transform.localPosition=pos;g.transform.localScale=scale;var c=g.GetComponent<Collider>();c.enabled=false;Destroy(c);g.GetComponent<Renderer>().sharedMaterial=m;}
    void Start(){
        bone=Mat(new Color(.9f,.85f,.72f));dark=Mat(new Color(.16f,.09f,.25f));glow=Mat(new Color(.7f,.25f,1));
        if(glow.HasProperty("_EmissionColor")){glow.EnableKeyword("_EMISSION");glow.SetColor("_EmissionColor",new Color(.7f,.15f,1)*2);}
        var cc=GetComponent<CharacterController>();float bottom=cc?cc.center.y-cc.height*.5f:0;
        body=Joint("Gloom Skeleton",transform,new Vector3(0,bottom,0));
        if(cc)body.localScale=Vector3.one*(cc.height/2f);
        Shape(PrimitiveType.Sphere,body,new Vector3(0,1.66f,0),new Vector3(.66f,.62f,.57f),bone);
        Shape(PrimitiveType.Cube,body,new Vector3(0,1.43f,.12f),new Vector3(.36f,.18f,.34f),bone);
        for(int i=-1;i<=1;i+=2){Shape(PrimitiveType.Sphere,body,new Vector3(i*.15f,1.69f,.25f),new Vector3(.19f,.22f,.12f),dark);Shape(PrimitiveType.Sphere,body,new Vector3(i*.15f,1.69f,.31f),new Vector3(.09f,.12f,.045f),glow);}
        Shape(PrimitiveType.Capsule,body,new Vector3(0,1.04f,0),new Vector3(.14f,.28f,.14f),bone);
        for(int j=0;j<3;j++)Shape(PrimitiveType.Sphere,body,new Vector3(0,1.04f+j*.11f,0),new Vector3(.43f-j*.035f,.09f,.28f),bone);
        Shape(PrimitiveType.Sphere,body,new Vector3(0,.82f,0),new Vector3(.36f,.23f,.25f),dark);
        Shape(PrimitiveType.Cube,body,new Vector3(0,1.02f,-.19f),new Vector3(.48f,.65f,.06f),dark);
        leftLeg=Limb(-1,false);rightLeg=Limb(1,false);leftArm=Limb(-1,true);rightArm=Limb(1,true);last=transform.position;
        var cam=Camera.main;if(cam)cam.cullingMask|=1<<body.gameObject.layer;
    }
    Transform Limb(int side,bool arm){var p=Joint(arm?"Arm":"Leg",body,new Vector3(side*(arm?.30f:.13f),arm?1.27f:.78f,0));float len=arm?.45f:.65f;Shape(PrimitiveType.Capsule,p,new Vector3(0,-len*.25f,0),new Vector3(.12f,len*.25f,.12f),bone);Shape(PrimitiveType.Sphere,p,new Vector3(0,-len*.5f,0),Vector3.one*.15f,bone);Shape(PrimitiveType.Capsule,p,new Vector3(0,-len*.75f,0),new Vector3(.10f,len*.25f,.10f),bone);Shape(PrimitiveType.Sphere,p,new Vector3(0,-len,.05f),new Vector3(.17f,.14f,.24f),arm?bone:dark);return p;}
    void LateUpdate(){if(!body)return;var d=transform.position-last;last=transform.position;d.y=0;float speed=d.magnitude/Mathf.Max(Time.deltaTime,.001f);phase+=Time.deltaTime*Mathf.Min(speed*3,15);float swing=Mathf.Sin(phase)*Mathf.Min(speed*9,45);leftLeg.localRotation=Quaternion.Euler(swing,0,0);rightLeg.localRotation=Quaternion.Euler(-swing,0,0);leftArm.localRotation=Quaternion.Euler(-swing*.5f,0,-12);rightArm.localRotation=Quaternion.Euler(-65,0,12);}
    void OnDestroy(){if(body)Destroy(body.gameObject);if(bone)Destroy(bone);if(dark)Destroy(dark);if(glow)Destroy(glow);}
}
