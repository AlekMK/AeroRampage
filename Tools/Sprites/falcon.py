"""Builds the Falcon model and renders its side-view sprite.

Run with Blender's Python module:  pip install bpy
    python falcon.py OUTPUT.png
"""
import math
import sys

import bpy
from mathutils import Vector

bpy.ops.wm.read_factory_settings(use_empty=True)
scene = bpy.context.scene


def material(name, color, metallic=0.35, rough=0.38, emit=0.0):
    mat = bpy.data.materials.new(name)
    mat.use_nodes = True
    bsdf = mat.node_tree.nodes["Principled BSDF"]
    bsdf.inputs["Base Color"].default_value = (*color, 1)
    bsdf.inputs["Metallic"].default_value = metallic
    bsdf.inputs["Roughness"].default_value = rough
    if emit:
        bsdf.inputs["Emission Color"].default_value = (*color, 1)
        bsdf.inputs["Emission Strength"].default_value = emit
    return mat


WHITE = material("white", (0.72, 0.75, 0.80))
GRAY = material("gray", (0.20, 0.22, 0.26), 0.7, 0.35)
DARK = material("dark", (0.025, 0.03, 0.04), 0.8, 0.3)
BLUE = material("blue", (0.01, 0.16, 0.75), 0.3, 0.32)
GLASS = material("glass", (0.01, 0.07, 0.22), 0.9, 0.06)
FLAME = material("flame", (0.02, 0.22, 1.0), emit=1.6)
CORE = material("core", (0.55, 0.85, 1.0), emit=5.0)

# The whole aircraft hangs from one object so it can be rolled towards the camera.
root = bpy.data.objects.new("falcon", None)
scene.collection.objects.link(root)


def add(name, verts, faces, materials, pick=None, smooth=False, bevel=0.0):
    mesh = bpy.data.meshes.new(name)
    mesh.from_pydata(verts, [], faces)
    mesh.update()
    for m in materials:
        mesh.materials.append(m)
    for poly in mesh.polygons:
        poly.use_smooth = smooth
        if pick:
            poly.material_index = pick(poly.center)
    obj = bpy.data.objects.new(name, mesh)
    scene.collection.objects.link(obj)
    obj.parent = root
    if bevel:
        mod = obj.modifiers.new("bevel", "BEVEL")
        mod.width = bevel
        mod.segments = 2
    return obj


def loft(name, stations, materials, pick=None, y=0.0, sides=28, power=0.85):
    """Skins cross-sections given as (x, half width, half height, z)."""
    verts, faces = [], []
    for x, w, h, z in stations:
        for i in range(sides):
            a = 2 * math.pi * i / sides
            c, s = math.cos(a), math.sin(a)
            verts.append((x, y + w * math.copysign(abs(c) ** power, c),
                          z + h * math.copysign(abs(s) ** power, s)))
    for k in range(len(stations) - 1):
        for i in range(sides):
            a, b = k * sides + i, k * sides + (i + 1) % sides
            faces.append((a, b, b + sides, a + sides))
    faces.append(tuple(range(sides))[::-1])
    faces.append(tuple(range((len(stations) - 1) * sides, len(stations) * sides)))
    return add(name, verts, faces, materials, pick, smooth=True)


def slab(name, outline, thickness, mat, axis):
    """Extrudes a flat outline along the given axis."""
    offset = Vector((0, 0, 0))
    offset[axis] = thickness / 2
    verts = [tuple(Vector(p) - offset) for p in outline] + [tuple(Vector(p) + offset) for p in outline]
    n = len(outline)
    faces = [tuple(range(n))[::-1], tuple(range(n, 2 * n))]
    faces += [(i, (i + 1) % n, (i + 1) % n + n, i + n) for i in range(n)]
    return add(name, verts, faces, [mat], bevel=thickness * 0.3)


def fuselage_colour(c):
    if c.x > 3.55:
        return 1                              # blue nose tip
    if -2.2 < c.x < 2.6 and -0.12 < c.z < 0.06:
        return 1                              # blue side stripe
    if c.z < -0.26:
        return 2                              # gray belly
    return 0


loft("fuselage", [
    (-3.0, 0.55, 0.36, 0.02), (-2.0, 0.66, 0.46, 0.04), (-0.6, 0.62, 0.50, 0.05),
    (0.6, 0.52, 0.48, 0.06), (1.7, 0.40, 0.40, 0.03), (2.8, 0.26, 0.27, -0.03),
    (3.7, 0.13, 0.14, -0.07), (4.55, 0.01, 0.01, -0.10),
], [WHITE, BLUE, GRAY], fuselage_colour)

loft("canopy", [
    (0.15, 0.10, 0.06, 0.44), (0.6, 0.27, 0.27, 0.50), (1.25, 0.30, 0.35, 0.45),
    (1.95, 0.22, 0.25, 0.34), (2.55, 0.03, 0.03, 0.20),
], [GLASS], power=1.0)

loft("spine", [(-2.6, 0.12, 0.08, 0.46), (-0.8, 0.22, 0.20, 0.48), (0.4, 0.18, 0.14, 0.46)], [GRAY])

for side in (-1, 1):
    # Intakes and engines
    loft("intake", [(-0.6, 0.26, 0.30, -0.14), (0.9, 0.22, 0.27, -0.15), (1.15, 0.20, 0.24, -0.16)],
         [GRAY], y=side * 0.58, power=0.6)
    loft("intake_mouth", [(1.14, 0.15, 0.18, -0.16), (1.17, 0.14, 0.17, -0.16)], [DARK], y=side * 0.58, power=0.6)
    loft("nacelle", [(-3.35, 0.30, 0.30, -0.06), (-2.4, 0.36, 0.36, -0.08), (-0.6, 0.30, 0.32, -0.12)],
         [WHITE, GRAY], lambda c: 1 if c.x < -2.55 else 0, y=side * 0.46)
    loft("nozzle", [(-3.78, 0.25, 0.25, -0.06), (-3.35, 0.31, 0.31, -0.06)], [DARK], y=side * 0.46)
    loft("ring", [(-3.84, 0.19, 0.19, -0.06), (-3.77, 0.19, 0.19, -0.06)], [CORE], y=side * 0.46)
    loft("flame", [(-5.25, 0.01, 0.01, -0.06), (-4.5, 0.10, 0.10, -0.06), (-3.82, 0.17, 0.17, -0.06)],
         [FLAME], y=side * 0.46)

    # Swept main wing with a blue outer panel
    s = side
    slab("wing", [(1.1, s * 0.5, -0.08), (-1.35, s * 2.5, -0.12), (-2.15, s * 2.5, -0.12), (-2.2, s * 0.5, -0.08)],
         0.10, WHITE, 2)
    slab("wing_panel", [(-0.45, s * 1.75, -0.05), (-1.35, s * 2.48, -0.07), (-2.1, s * 2.48, -0.07), (-2.13, s * 1.75, -0.05)],
         0.07, BLUE, 2)
    slab("missile_rail", [(-1.0, s * 2.55, -0.12), (-2.2, s * 2.55, -0.12), (-2.2, s * 2.65, -0.12), (-1.0, s * 2.65, -0.12)],
         0.12, GRAY, 2)
    # Tailplanes
    slab("tailplane", [(-2.25, s * 0.6, -0.05), (-3.25, s * 1.55, -0.05), (-3.7, s * 1.55, -0.05), (-3.3, s * 0.6, -0.05)],
         0.08, BLUE, 2)

    # Twin vertical stabilizers, leaning outwards
    def lean(x, z, s=side):
        return (x, s * (0.45 + 0.35 * (z - 0.3)), z)

    slab("fin", [lean(-1.25, 0.3), lean(-2.55, 1.65), lean(-3.15, 1.65), lean(-2.95, 0.3)], 0.08, WHITE, 1)
    slab("fin_tip", [lean(-2.22, 1.32), lean(-2.55, 1.66), lean(-3.16, 1.66), lean(-3.10, 1.32)], 0.11, BLUE, 1)

# Cannon barrels under the nose
for side in (-1, 1):
    loft("cannon", [(1.3, 0.055, 0.055, -0.36), (2.85, 0.045, 0.045, -0.36)], [DARK], y=side * 0.30)

root.rotation_euler.x = math.radians(20)  # show a little of the top and both wings

camera_data = bpy.data.cameras.new("camera")
camera_data.type = "ORTHO"
camera_data.ortho_scale = 10.4
camera = bpy.data.objects.new("camera", camera_data)
camera.location = (-0.35, -20, 0.22)
camera.rotation_euler = (math.radians(90), 0, 0)
scene.collection.objects.link(camera)
scene.camera = camera


def sun(energy, color, rx, ry):
    light = bpy.data.lights.new("sun", "SUN")
    light.energy = energy
    light.color = color
    obj = bpy.data.objects.new("sun", light)
    obj.rotation_euler = (math.radians(rx), math.radians(ry), 0)
    scene.collection.objects.link(obj)


sun(3.2, (1.0, 0.96, 0.92), 38, -30)   # key, from above and ahead of the camera
sun(1.0, (0.5, 0.65, 1.0), 80, 55)     # cool fill
sun(2.0, (0.3, 0.55, 1.0), -55, 20)    # blue rim from behind

world = bpy.data.worlds.new("world")
world.use_nodes = True
background = world.node_tree.nodes["Background"]
background.inputs["Color"].default_value = (0.20, 0.27, 0.40, 1)
background.inputs["Strength"].default_value = 0.8
scene.world = world

scene.render.engine = "CYCLES"
scene.cycles.samples = 96
scene.render.film_transparent = True
scene.render.resolution_x = 192   # its exact size on a 1920x1080 screen
scene.render.resolution_y = 72
scene.view_settings.view_transform = "Standard"
scene.render.filepath = sys.argv[-1]
bpy.ops.render.render(write_still=True)
