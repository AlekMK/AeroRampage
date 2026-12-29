"""Renders the LEVIATHAN sprites: hull, turret mount and turret barrels.

    pip install bpy
    python leviathan.py OUTPUT_FOLDER

The model is built in the game's own units (x right, y down, from the sprite's top
left corner), so it lines up with the hit boxes in Data/leviathan.json.
"""
import math
import sys

import bpy

PIXELS_PER_UNIT = 4  # 1920x1080 screen / 480x270 game units
out = sys.argv[-1]


def reset(width, height):
    global scene, WIDTH, HEIGHT, ARMOR, PLATE, DARK, RED, GLOW
    bpy.ops.wm.read_factory_settings(use_empty=True)
    scene = bpy.context.scene
    WIDTH, HEIGHT = width, height
    ARMOR = material("armor", (0.085, 0.095, 0.115), 0.75, 0.38)
    PLATE = material("plate", (0.17, 0.18, 0.21), 0.7, 0.42)
    DARK = material("dark", (0.018, 0.02, 0.025), 0.8, 0.35)
    RED = material("red", (1.0, 0.035, 0.015), emit=3.0)
    GLOW = material("glow", (1.0, 0.28, 0.08), emit=4.0)


def material(name, color, metallic=0.3, rough=0.4, emit=0.0):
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


def point(x, y, depth):
    return (x - WIDTH / 2, depth, HEIGHT / 2 - y)


def shape(outline, mat, front=-8.0, back=8.0, bevel=1.2):
    """Extrudes a side-view outline from the front depth to the back depth."""
    n = len(outline)
    verts = [point(x, y, front) for x, y in outline] + [point(x, y, back) for x, y in outline]
    faces = [tuple(range(n)), tuple(range(n, 2 * n))[::-1]]
    faces += [(i, i + n, (i + 1) % n + n, (i + 1) % n) for i in range(n)]
    mesh = bpy.data.meshes.new("shape")
    mesh.from_pydata(verts, [], faces)
    mesh.materials.append(mat)
    obj = bpy.data.objects.new("shape", mesh)
    scene.collection.objects.link(obj)
    if bevel:
        mod = obj.modifiers.new("bevel", "BEVEL")
        mod.width = bevel
        mod.segments = 2
    return obj


def box(x, y, w, h, mat, front=-9.0, back=-7.0, bevel=0.4):
    return shape([(x, y), (x + w, y), (x + w, y + h), (x, y + h)], mat, front, back, bevel)


def disc(x, y, radius, mat, front, back, sides=32, bevel=0.3):
    outline = [(x + radius * math.cos(2 * math.pi * i / sides),
                y + radius * math.sin(2 * math.pi * i / sides)) for i in range(sides)]
    return shape(outline, mat, front, back, bevel)


def render(name):
    camera_data = bpy.data.cameras.new("camera")
    camera_data.type = "ORTHO"
    camera_data.ortho_scale = max(WIDTH, HEIGHT)
    camera = bpy.data.objects.new("camera", camera_data)
    camera.location = (0, -500, 0)
    camera.rotation_euler = (math.radians(90), 0, 0)
    scene.collection.objects.link(camera)
    scene.camera = camera
    for energy, color, rx, ry in ((3.5, (1.0, 0.92, 0.86), 40, -35),
                                  (1.2, (0.55, 0.68, 1.0), 75, 50),
                                  (2.5, (1.0, 0.35, 0.25), -55, 25)):
        light = bpy.data.lights.new("sun", "SUN")
        light.energy, light.color = energy, color
        obj = bpy.data.objects.new("sun", light)
        obj.rotation_euler = (math.radians(rx), math.radians(ry), 0)
        scene.collection.objects.link(obj)
    world = bpy.data.worlds.new("world")
    world.use_nodes = True
    background = world.node_tree.nodes["Background"]
    background.inputs["Color"].default_value = (0.22, 0.28, 0.42, 1)
    background.inputs["Strength"].default_value = 0.9
    scene.world = world
    scene.render.engine = "CYCLES"
    scene.cycles.samples = 64
    scene.render.film_transparent = True
    scene.render.resolution_x = WIDTH * PIXELS_PER_UNIT
    scene.render.resolution_y = HEIGHT * PIXELS_PER_UNIT
    scene.view_settings.view_transform = "Standard"
    scene.render.filepath = f"{out}/{name}.png"
    bpy.ops.render.render(write_still=True)


def hull():
    reset(200, 72)
    # Main hull, pointed nose to the left.
    shape([(2, 37), (30, 25), (60, 20), (168, 20), (180, 26), (180, 48), (164, 53),
           (60, 53), (34, 48)], ARMOR, -14, 14, 2.5)
    shape([(8, 37), (32, 28), (62, 25), (92, 25), (84, 36)], PLATE, -16, -13)
    shape([(36, 41), (90, 41), (100, 50), (50, 50)], PLATE, -16, -13)
    shape([(130, 24), (164, 24), (174, 33), (138, 33)], PLATE, -16, -13)
    # Command superstructure and antennas.
    shape([(92, 20), (100, 11), (150, 11), (162, 20)], ARMOR, -9, 9)
    shape([(108, 11), (114, 6), (136, 6), (142, 11)], PLATE, -7, 7)
    for x, top in ((118, 0.5), (126, 2), (132, 1)):
        box(x, top, 1.0, 6, DARK, -2, 0, 0)
        box(x - 0.3, top, 1.6, 1.4, RED, -3, -2, 0)
    for x in range(102, 150, 9):
        box(x, 14, 5, 2.2, RED, -11, -9)
    # Turret mounting plates.
    box(48, 18, 30, 4, DARK, -16, 6)
    box(48, 51, 30, 4, DARK, -16, 6)
    # Central reactor.
    disc(112, 37, 14, PLATE, -18, -13)
    disc(112, 37, 10.5, DARK, -19, -17)
    disc(112, 37, 7, RED, -20, -18)
    disc(112, 37, 3, GLOW, -21, -19)
    for x, y in ((112, 25.5), (112, 48.5), (100.5, 37), (123.5, 37)):
        box(x - 2, y - 2, 4, 4, DARK, -20, -17)
    # Missile pods.
    for left in (64, 136):
        box(left, 39, 20, 11, PLATE, -19, -13, 1.0)
        for i in range(3):
            for j in range(2):
                disc(left + 4.5 + i * 5.5, 42 + j * 5, 1.7, RED, -21, -18, 12, 0)
    # Engines: three near, three behind.
    for i, y in enumerate((24, 37, 50)):
        box(166, y - 6, 26, 12, ARMOR, -20, -10, 3.5)
        box(172, y - 6.5, 3, 13, PLATE, -21, -10)
        box(190, y - 4.5, 4, 9, DARK, -19, -11, 1)
        box(193.5, y - 3.2, 5.5, 6.4, GLOW, -18, -12, 2)
    # Panel lines, windows and belly details.
    for x in (44, 58, 92, 130, 156):
        box(x, 23, 0.7, 27, DARK, -15, -14, 0)
    for x in range(24, 60, 6):
        box(x, 35, 3, 1.6, RED, -17, -15, 0)
    for x, h in ((84, 8), (94, 5), (128, 7), (150, 5)):
        shape([(x, 53), (x + 7, 53), (x + 4.5, 53 + h), (x + 2.5, 53 + h)], DARK, -6, 4, 0.5)
    render("leviathan")


def turret():
    reset(28, 18)
    shape([(3, 18), (6, 11), (22, 11), (25, 18)], PLATE, -9, 3)
    disc(14, 9, 8.5, ARMOR, -13, -7, 32, 1.5)
    disc(14, 9, 3, RED, -15, -13)
    render("turret")


def barrel():
    reset(24, 8)
    # Points left; the game rotates it around its right end.
    for y in (1.0, 5.0):
        box(0, y, 21, 2.0, PLATE, -3, 1, 0.5)
        box(0, y - 0.4, 3, 2.8, DARK, -4, 2, 0.3)
    box(17, 0.5, 7, 7, ARMOR, -4, 2, 1.0)
    render("turret_barrel")


hull()
turret()
barrel()
