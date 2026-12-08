# Scrinium logo

Scrinium's logo is an open forest-green chest holding three books, surrounded
by a circular gold halo. The halo expresses enlightenment through education and
reading. The user approved this design on December 4, 2026.

## Where to see it

Close and reopen Scrinium. The logo appears beside **Scrinium** above the
navigation, in the window title bar and taskbar, and on the published executable.
It uses the same colours in light and dark mode. The isolated demo retains its
**TEST PROFILE** banner.

For existing shortcuts, run `scripts/create-shortcut.ps1` from the repository
folder once. This updates **Scrinium** and **Scrinium - Demo** to use the logo;
open either shortcut as usual. Shortcuts continue building the current app
before launch. Windows may take a moment to refresh a cached shortcut icon.
No library import or profile change is needed.

## Assets and rebuilding

- `src/Scrinium.App/Assets/scrinium-logo.png` is the approved 1254 × 1254 PNG,
  retained byte-for-byte with its transparent background. It is embedded as a
  WPF resource, so the app does not depend on a separate image file at runtime.
- `src/Scrinium.App/Assets/scrinium.ico` packages the same artwork at 16, 20, 24,
  32, 40, 48, 64, 128 and 256 pixels. It is both the executable's application icon
  and a WPF resource used by the shared window style. Shortcuts reference this
  tracked icon directly, so their icon works even before the first build.
- Run `scripts/create-app-icon.ps1` on Windows to rebuild the ICO after an
  intentional source-image replacement. It uses Windows' bundled System.Drawing
  support, preserves alpha and aspect ratio, and requires no image service or
  additional package. It is not run on every build; the ICO is tracked in Git.
- Run `scripts/check.ps1`, `scripts/build.ps1`, then
  `scripts/build.ps1 -Publish` to validate and refresh the local Windows package.
  Regenerate shortcuts if the checkout is moved to a different folder.

This is raster artwork, not an editable vector master. Very small Windows icons
show the emblem's silhouette and colours with less internal book detail.

## Artwork provenance

Created with the built-in imagegen tool and refined in this chat. The approved
chest was the edit target; the user-supplied saint image was a reference for the
gold halo and illumination only. No portrait or landscape from that reference
is included. The original outputs remain outside the repository; the selected
halo artwork is the tracked PNG above. No online generation is used by the app.

The final edit brief was:

> Add one complete circular golden halo behind and around the existing open
> chest, so the overall logo has a circular emblem silhouette and conveys
> enlightenment through books and education. Scale the chest to fit comfortably
> inside the circle. Use an elegant warm gold ring, a luminous inner rim and a
> few restrained radial light accents. Preserve the raised lid, three upright
> books, central clasp, corner fittings, green/sage/ochre/terracotta/parchment
> palette and gently shaded illustrated style. Keep a transparent background
> outside the circle, generous padding and no text, portrait or extra objects.
