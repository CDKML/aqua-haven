"""Run with Blender 5.3 --background --factory-startup --python-exit-code 1 --python ArtSource/Blender/goldie.py"""
from pathlib import Path
import math
import bpy
from mathutils import Vector

source = Path(__file__).resolve().parent
root = source.parents[1]
export = root / "AquaHaven/Assets/AquaHaven/Content/Art/Goldie"
export.mkdir(parents=True, exist_ok=True)
bpy.ops.wm.read_factory_settings(use_empty=True)
scene = bpy.context.scene
scene.view_settings.view_transform = 'Standard'
scene.render.engine = 'CYCLES'
scene.cycles.samples = 4
scene.render.film_transparent = True
scene.render.resolution_x = scene.render.resolution_y = 512
scene.render.resolution_percentage = 100
mat = bpy.data.materials.new('MAT_Goldie_Matte')
if not mat.node_tree:
    mat.use_nodes = True
nodes = mat.node_tree.nodes
nodes.clear()
out = nodes.new('ShaderNodeOutputMaterial')
color = nodes.new('ShaderNodeVertexColor')
color.layer_name = 'Paint'
ink = nodes.new('ShaderNodeEmission')
mat.node_tree.links.new(color.outputs[0], ink.inputs[0])
mat.node_tree.links.new(ink.outputs[0], out.inputs[0])
parts = []


def mesh(name, verts, faces, shades, pivot=(0, 0, 0)):
    data = bpy.data.meshes.new(name)
    data.from_pydata([Vector(v)-Vector(pivot) for v in verts], [], faces)
    data.update()
    obj = bpy.data.objects.new(name, data)
    scene.collection.objects.link(obj)
    obj.location = pivot
    data.materials.append(mat)
    layer = data.color_attributes.new(name='Paint', type='BYTE_COLOR', domain='CORNER')
    for poly, shade in zip(data.polygons, shades):
        rgba = tuple(v/255 for v in bytes.fromhex(shade)) + (1,)
        for i in poly.loop_indices:
            layer.data[i].color_srgb = rgba
    parts.append(obj)
    return obj


def oval(name, center, size, palette, count=16, bands=10):
    verts, faces, shades = [], [], []
    for i in range(bands+1):
        a = math.pi*i/bands
        for j in range(count):
            b = math.tau*j/count
            x, y, z = math.sin(a)*math.cos(b), math.sin(a)*math.sin(b), math.cos(a)
            if name == 'CHR_Goldie':
                z += .13*x
                y *= 1+.17*x
            verts.append(tuple(p+r*v for p,r,v in zip(center,size,(x,y,z))))
            if not i:
                continue
            k = i*count+j
            n = i*count+(j+1)%count
            faces.append((k-count,k,n,n-count))
            shades.append(palette[i-1] if isinstance(palette,list) else palette)
    mesh(name, verts, faces, shades)


def fin(name, spine, colors):
    # Tapered cross sections (x,z,half-height,depth) with a thin raised rim.
    verts, faces, shades = [], [], []
    for i, (x,z,h,d) in enumerate(spine):
        for j in range(10):
            a = math.tau*j/10
            verts.append((x, d+.055*math.sin(a), z+h*math.cos(a)))
            if i:
                k = i*10+j
                n = i*10+(j+1)%10
                faces.append((k-10,k,n,n-10))
                shades.append(colors[min(j,9-j)])
    faces.extend([tuple(range(10)), tuple(range(len(verts)-1,len(verts)-11,-1))])
    shades.extend([colors[0], colors[1]])
    x,z,_,d = spine[0]
    return mesh(name,verts,faces,shades,(x,d,z))


oval('CHR_Goldie',(.28,0,0),(.66,.36,.509),
     ['FFCF78','FFB14B','F2A24B','F99839','F88830','F9E3C2','F9E3C2','F9E3C2','F1C395','E7A47D'],24)
fire = ['FFE29D','FFB543','EF752F','F2A24B','B94C2A']
cream = ['FFEEBE','F9E3C2','FFBB62','FF993E','D86632']
fin('Crest',[(.35,.42,.04,0),(.18,.56,.14,0),(-.07,.62,.20,0),(-.24,.64,.19,0),
             (-.30,.72,.10,0),(-.47,.73,.02,0)],fire)
for i in [-1,0,1]:
    fan = fin('Fan'+str(i),[(-.26,-.07,.10,0),(-.48,.21*i-.08,.15,0),
              (-.68,.29*i-.08,.164,.04),(-.82,.31*i-.07,.122,.08),
              (-.98+.10*abs(i),.32*i-.12,.022,.09)],cream)
    for frame, angle in [(1,0),(7,22),(13,0),(19,-22),(25,0)]:
        fan.rotation_euler.z = math.radians(angle)
        fan.keyframe_insert(data_path='rotation_euler',frame=frame)
    fan.animation_data.action.name = 'ANIM_Goldie_Swim_'+str(i)
for side in [-1,1]:
    s = side
    fin('Flipper',[(.22,-.08,.018,.36*s),(.12,-.12,.088,.40*s),(.01,-.14,.09,.43*s),
                   (-.08,-.10,.018,.48*s)],fire)
    fin('Ventral',[(.32,-.4,.046,s*.12),(.25,-.54,.102,s*.17),(.14,-.61,.086,s*.20),
                   (.01,-.66,.018,s*.21)],fire)
    for name,x,y,z,w,h,col in [
            ('Line',.62,.322,.16,.20,.215,'592E25'),('Eye',.62,.35,.16,.181,.196,'FFF4DA'),
            ('Iris',.69,.38,.16,.105,.14,'87411E'),('Pupil',.70,.404,.18,.09,.105,'321D1B'),
            ('Glint',.68,.433,.235,.034,.036,'FFFFEE'),('Cheek',.44,.36,-.093,.083,.05,'F9A589'),
            ('Dot',.14,.338,.202,.045,.055,'FFD373')]:
        oval(name,(x,y*s,z),(w,.031,h),col,10,5)
oval('Lips',(.93,0,.026),(.066,.118,.043),'AE492A',12,6)
scene.frame_start, scene.frame_end = 1,24
scene.frame_set(1)
scene.render.fps = 24
bpy.ops.object.camera_add(location=(0,-6,0),rotation=(math.pi/2,0,0))
cam = scene.camera = bpy.context.object
cam.data.type = 'ORTHO'
cam.data.ortho_scale = 2.22
bpy.ops.object.select_all(action='DESELECT')
for obj in parts:
    obj.select_set(True)
bpy.context.view_layer.objects.active = parts[0]
print('Triangles:',sum(len(p.vertices)-2 for o in parts for p in o.data.polygons))
bpy.ops.export_scene.fbx(filepath=str(export/'Goldie.fbx'),use_selection=True,
                         apply_scale_options='FBX_SCALE_ALL',axis_forward='-Z',axis_up='Y',
                         colors_type='SRGB',bake_anim=False)
bpy.context.preferences.filepaths.save_version = 0
scene.render.filepath = '//Goldie.png'
bpy.ops.wm.save_as_mainfile(filepath=str(source/'Goldie.blend'),relative_remap=True)
bpy.ops.render.render(write_still=True)

