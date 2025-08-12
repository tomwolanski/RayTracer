namespace RayTracer

module Util =
    
    let orderDesc t =
        match t with
        | (a, b) when a < b -> (a, b)
        | (a, b)            -> (b, a)


////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

[<Struct>]
type Vector3d = { X: float; Y: float; Z: float; }

module Vector3d =

    let create3 x y z =
        {X=x; Y=y; Z=z}
        
    let create1 u =
        create3 u u u
        
    let length v =
         v.X * v.X + v.Y * v.Y + v.Z * v.Z
         |> sqrt
        
    let private operandApply op v1 v2 = 
        let x = op v1.X v2.X
        let y = op v1.Y v2.Y
        let z = op v1.Z v2.Z
        create3 x y z    
            
    let normalize v =
        length v 
        |> create1
        |> operandApply (/) v 
        
    let add v1 v2 = 
        operandApply (+) v1 v2
            
    let substract v1 v2 = 
        operandApply (-) v1 v2
            
    let dotProduct v1 v2 =
       let m = operandApply (*) v1 v2
       m.X + m.Y + m.Z

    let crossProduct v1 v2 =
       let x = v1.Y * v2.Z - v1.Z * v2.Y
       let y = v1.Z * v2.X - v1.X * v2.Z
       let z = v1.X * v2.Y - v1.Y * v2.X
       create3 x y z
       
    let negate v =
        create3 -v.X -v.Y -v.Z
        
    let mult s v = 
        create1 s
        |> operandApply (*) v 
       

////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

[<Struct>]
type Color = { R: float; G: float; B: float; }

module Color =

    //[<Struct>]
    //type T = { R: float; G: float; B: float; }

    let create r g b =
        let crop = min 255.0    
        {R=crop r; G=crop g; B=crop b}
       
    let black = create 0.0 0.0 0.0 
    
    let white = create 255.0 255.0 255.0
        
    let blend c1 c2 =
        let r = c1.R + c2.R
        let g = c1.G + c2.G
        let b = c1.B + c2.B
        create r g b
    
    
////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

[<Struct>]
type Ray = { Point: Vector3d; Direction: Vector3d }

module Ray =
    
    //[<Struct>]
    //type T = { Point: Vector3d.T; Direction: Vector3d.T }
    
    let create point direction = 
        {Point=point; Direction=direction}
    

////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

type Plane = { Point: Vector3d; Norm: Vector3d; }

module Plane = 

    //type T = { Point: Vector3d.T; Norm: Vector3d.T; }
    
    let findHitPoint (plane: Plane) (ray: Ray) = 
        let norm = plane.Norm
        let negNorm = Vector3d.negate norm
        
        let calcPoint =
            let var1 = Vector3d.substract plane.Point ray.Point
            let var2 = Vector3d.dotProduct norm var1
            let var3 = Vector3d.dotProduct norm ray.Direction
            let var4 = var2 / var3
            
            match var4 with
            | t when t > 0.0 -> ray.Direction |> Vector3d.mult t |> Some
            | _              -> None
            
        match Vector3d.dotProduct norm ray.Direction with
        | 0.0 -> None
        | _   -> calcPoint
        
    let getNormalAtPont plane point =
        plane.Norm
     

////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

type Sphere = { Center: Vector3d; Radius: float; }   

module Sphere = 

    let findHitPoint (sphere: Sphere) (ray: Ray) = 
        let originOffset = Vector3d.substract ray.Point sphere.Center;
        let radSquare = sphere.Radius * sphere.Radius
        
        let b = Vector3d.dotProduct ray.Direction originOffset * 2.0
        let c = Vector3d.dotProduct originOffset originOffset - radSquare;
        let dist = b * b - 4.0 * c;
        
        match dist with
        | d when d < 0.0 -> None
        | _ -> 
                let q =
                    let getQImpl op = 
                        let g = sqrt dist |> op -b
                        g / 2.0
                            
                    match b with 
                    | _ when b > 0.0 -> getQImpl (-)
                    | _              -> getQImpl (+) 
                   
                let t = ( q, c/q ) |> Util.orderDesc
                let calcPoint dist =
                    ray.Direction
                    |> Vector3d.mult dist 
                    |> Vector3d.add ray.Point
                    
                match t with
                | (t0, t1) when t0 < 0.0 -> None
                | (t0, t1) when t1 < 0.0 -> calcPoint t1 |> Some
                | (t0, t1)               -> calcPoint t0 |> Some
     
    let getNormalAtPont sphere point =
        Vector3d.substract point sphere.Center
        |> Vector3d.normalize   

////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////      


type Geometry = 
    | Plane of Plane
    | Sphere of Sphere


type ColoredGeometry = {
    G: Geometry
    C: Color
}
            

////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

type Hit = { Point: Vector3d; Norm: Vector3d; Geom: ColoredGeometry; Ray: Ray }

module Hit = 
    
    //type T = { Point: Vector3d.T; Norm: Vector3d.T; Geom: ColoredGeometry; Ray: Ray.T }
    
    let find ray geom =
        let dummy = Vector3d.create1 1.0
    
        let getHitPoint = 
            match geom.G with
            | Plane  g -> Plane.findHitPoint g
            | Sphere g -> Sphere.findHitPoint g
    
        let getNormalAtPoint = 
            match geom.G with
            | Plane  g -> Plane.getNormalAtPont g 
            | Sphere g -> Sphere.getNormalAtPont g 
    
        let produceHitInfo p = 
            let norm = getNormalAtPoint p
            { Point = p; Norm=norm; Geom=geom; Ray=ray; }
            
        ray
        |> getHitPoint
        |> Option.map produceHitInfo


////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

type Camera = {
        Location: Vector3d;
        LookAt: Vector3d;
    }   

module Camera = 
     
    //type T = {
    //    Location: Vector3d.T;
    //    LookAt: Vector3d.T;
    //}   

    let create location lookAt = 
        { Location=location; LookAt=lookAt }

    let getRay camera y x =
        let dx = x   - camera.Location.X
        let dy = y   - camera.Location.Y
        let dz = 1.0 - camera.Location.Z
   
        let v = Vector3d.create3 dx -dy dz
        Ray.create camera.Location v


////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

type Scene = { 
    Camera: Camera
    Geoms: ColoredGeometry array
}


////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

module Tracer =

    let castRay scene ttl ray =
        
        let reflectRay (hit: Hit) =
            let ratio = 2.0 * Vector3d.dotProduct hit.Norm hit.Ray.Direction
            let dir = Vector3d.mult ratio hit.Norm |> Vector3d.substract hit.Ray.Direction
            Ray.create (Vector3d.add hit.Point dir) dir
            
        let getHitColor (hit: Hit) = 
                    let lambert = Vector3d.dotProduct hit.Norm hit.Ray.Direction
                    let phong = pown lambert 4
                    Color.create (hit.Geom.C.R * phong) (hit.Geom.C.G * phong) (hit.Geom.C.B * phong) 
            
        let geomHit ray = scene.Geoms
                                  |> Seq.map (fun g -> Hit.find ray g) 
                                  |> Seq.tryFind Option.isSome
                                  |> Option.bind (id)
                     
        let getColorAndReflectRay ray =        
            let impl h =
                let color = getHitColor h
                let reflect = reflectRay h
                (color, reflect) 
            
            ray |> geomHit |> Option.map impl
            
        let blendOoptColor col opt = 
            match opt with
            | Some c -> Color.blend col c |> Some
            | None -> col |> Some
            
            
        let rec getFinalColor ttl baseColor ray =
           match ttl with 
           | 0 -> baseColor
           | _ -> 
                let hit = getColorAndReflectRay ray
                match hit with
                | None -> baseColor
                | Some (color, reflection) -> 
                        let blended = blendOoptColor color baseColor
                        getFinalColor (ttl-1) blended reflection
                        
        
        getFinalColor ttl None ray
        