# GreenNest Design System
Tokens live in `wwwroot/css/design-system.css` as CSS custom properties; page styles
in `wwwroot/css/site.css`; behaviour in `wwwroot/js/site.js`. Never invent new colours
or button styles in views; reuse partials (`_ProductCard`, `_Toasts`).
Palette: Primary #315C43, Deep #203D2D, Sage #8FAE91, Soft Sage #E6EEE3, Ivory
#F8F7F1, White #FFFFFF, Earth #A47C56, Charcoal #28332D, Muted #748176, Border
#E2E7DE, Success #477B56, Warning #B98238, Danger #B64B43.
Dark theme (toggle, light default): bg #15231B, surface #20352A, secondary #294334,
text #E5EDE4, muted #A8B9AA, accent #A8C4A8.
Typography: Playfair Display for editorial headings, Inter for body/nav/buttons/forms
(Google Fonts with system fallbacks). Radius 16px cards / 10px inputs / pill buttons.
Subtle 180-250ms transitions, card hover lift + image zoom, toasts, quantity steppers;
`prefers-reduced-motion` respected. Labels always above inputs (never overlapping
placeholders), meaningful empty states and validation messages on every form.
