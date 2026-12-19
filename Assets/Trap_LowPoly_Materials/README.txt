Trap Low Poly Materials

Contains three Unity .mat materials:
- Trap_Body_Cream.mat: warm cream body
- Trap_Blades_OffWhite.mat: soft off-white blades
- Trap_Base_LightGray.mat: light gray base

Import:
1. Extract this folder into your Unity project's Assets folder (or drag the .mat files into the Project window).
2. Select each mesh/object in the trap hierarchy.
3. Drag the matching material onto its Mesh Renderer > Materials > Element 0.

Compatibility:
These files use Unity's built-in Standard shader, which is the safest choice when the render pipeline is unknown.
If your project uses URP or HDRP, the materials may need shader conversion:
- URP: Window > Rendering > Render Pipeline Converter, then convert Built-in materials to URP.
- HDRP: use the HDRP material upgrade/conversion workflow.
