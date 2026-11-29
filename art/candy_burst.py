"""Run Blender in background with an output directory after --."""
import math
from pathlib import Path
import sys

import bpy
from mathutils import Vector

out = Path(sys.argv[sys.argv.index("--") + 1]).resolve()
out.mkdir(parents=True, exist_ok=True)
bpy.ops.object.select_all(action="SELECT")
bpy.ops.object.delete(use_global=False)
scene = bpy.context.scene
scene.render.engine = "CYCLES"
scene.cycles.device = "CPU"
scene.cycles.samples = 10
scene.cycles.use_denoising = True
scene.render.threads_mode = "FIXED"
scene.render.threads = 4
scene.render.resolution_x = scene.render.resolution_y = 160
scene.render.resolution_percentage = 100
scene.render.film_transparent = True
scene.render.image_settings.color_mode = "RGBA"
scene.render.image_settings.file_format = "PNG"
scene.render.fps = 24
scene.frame_start, scene.frame_end = 1, 12
scene.world.color = (.23, .23, .23)

def material(name, rgba):
    mat = bpy.data.materials.new(name)
    mat.use_nodes = True
    shader = mat.node_tree.nodes.get("Principled BSDF")
    shader.inputs["Base Color"].default_value = (*rgba, 1)
    shader.inputs["Roughness"].default_value = .23
    shader.inputs["Coat Weight"].default_value = .38
    return mat

pink = material("Strawberry", (.96, .07, .35))
blue = material("Blue raspberry", (.035, .42, .95))
cream = material("Vanilla", (.96, .64, .37))

def star():
    verts = [(math.cos(i * math.pi / 5) * (1 if i % 2 == 0 else .48),
              math.sin(i * math.pi / 5) * (1 if i % 2 == 0 else .48), 0)
             for i in range(10)]
    mesh = bpy.data.meshes.new("Five point candy")
    mesh.from_pydata(verts, [], [list(range(10))])
    obj = bpy.data.objects.new("Candy spark", mesh)
    scene.collection.objects.link(obj)
    obj.modifiers.new("Sugar thickness", "SOLIDIFY").thickness = .3
    bevel = obj.modifiers.new("Rounded sugar", "BEVEL")
    bevel.width, bevel.segments = .12, 4
    obj.modifiers.new("Smooth highlights", "WEIGHTED_NORMAL")
    return obj

def pose(obj, frame, position, scale, spin):
    obj.location = position
    obj.scale = (scale, scale, scale)
    obj.rotation_euler = (.14, .15, spin)
    for part in ("location", "scale", "rotation_euler"):
        obj.keyframe_insert(data_path=part, frame=frame)

center = star()
center.data.materials.append(pink)
pose(center, 1, (0, 0, 0), .05, .14)
pose(center, 5, (0, 0, 0), .68, .55)
pose(center, 9, (0, 0, 0), .36, 1.15)
pose(center, 12, (0, 0, 0), .01, 1.42)
for i in range(9):
    angle = i * math.tau / 9
    orb = star()
    orb.data.materials.append((blue, pink, cream)[i % 3])
    x, y = math.cos(angle), math.sin(angle)
    pose(orb, 1, (x * .1, y * .1, .1), .01, angle)
    pose(orb, 5, (x * .9, y * .9, .1), .18 + .035 * (i % 3), angle + .7)
    pose(orb, 10, (x * 1.52, y * 1.52, .1), .12, angle + 1.9)
    pose(orb, 12, (x * 1.76, y * 1.76, .1), .01, angle + 2.2)

bpy.ops.object.camera_add(location=(0, 0, 7))
scene.camera = bpy.context.object
scene.camera.data.type = "ORTHO"
scene.camera.data.ortho_scale = 4.15
for name, pos, energy, color in [
    ("Key", (-2.5, 3.2, 5), 480, (.84, .9, 1)),
    ("Rim", (2.5, -.8, 3.5), 330, (1, .45, .64)),
    ("Fill", (.2, -2.7, 2.8), 225, (.45, .72, 1))
]:
    bpy.ops.object.light_add(type="AREA", location=pos)
    light = bpy.context.object
    light.name = name
    light.data.energy, light.data.color, light.data.size = energy, color, 3
    light.rotation_euler = (-Vector(pos)).to_track_quat("-Z", "Y").to_euler()
scene.frame_set(5)
bpy.ops.wm.save_as_mainfile(filepath=str(out / "CandyBurst.blend"))
for frame in range(1, 13):
    scene.frame_set(frame)
    scene.render.filepath = str(out / f"burst_{frame:02}.png")
    bpy.ops.render.render(write_still=True)
