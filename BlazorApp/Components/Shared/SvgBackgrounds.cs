namespace BlazorApp.Components.Shared;

public static class SvgBackgrounds
{
	#region Liquid Cheese

	public const string LiquidCheeseLightStyle = "background-color: lightgray;";
	public const string LiquidCheeseLight =
@"
<svg xmlns='http://www.w3.org/2000/svg' width='100%' height='100%' viewBox='0 0 1600 800'>
<g fill='white'>
<path fill-opacity='.3' d='M486 705.8c-109.3-21.8-223.4-32.2-335.3-19.4C99.5 692.1 49 703 0 719.8V800h843.8c-115.9-33.2-230.8-68.1-347.6-92.2C492.8 707.1 489.4 706.5 486 705.8z'/>
<path fill-opacity='.5' d='M1600 0H0v719.8c49-16.8 99.5-27.8 150.7-33.5c111.9-12.7 226-2.4 335.3 19.4c3.4 0.7 6.8 1.4 10.2 2c116.8 24 231.7 59 347.6 92.2H1600V0z'/>
<path fill-opacity='.3' d='M478.4 581c3.2 0.8 6.4 1.7 9.5 2.5c196.2 52.5 388.7 133.5 593.5 176.6c174.2 36.6 349.5 29.2 518.6-10.2V0H0v574.9c52.3-17.6 106.5-27.7 161.1-30.9C268.4 537.4 375.7 554.2 478.4 581z'/>
<path fill-opacity='.4' d='M0 0v429.4c55.6-18.4 113.5-27.3 171.4-27.7c102.8-0.8 203.2 22.7 299.3 54.5c3 1 5.9 2 8.9 3c183.6 62 365.7 146.1 562.4 192.1c186.7 43.7 376.3 34.4 557.9-12.6V0H0z'/>
<path fill-opacity='.5' d='M181.8 259.4c98.2 6 191.9 35.2 281.3 72.1c2.8 1.1 5.5 2.3 8.3 3.4c171 71.6 342.7 158.5 531.3 207.7c198.8 51.8 403.4 40.8 597.3-14.8V0H0v283.2C59 263.6 120.6 255.7 181.8 259.4z'/>
<path fill-opacity='.6' d='M1600 0H0v136.3c62.3-20.9 127.7-27.5 192.2-19.2c93.6 12.1 180.5 47.7 263.3 89.6c2.6 1.3 5.1 2.6 7.7 3.9c158.4 81.1 319.7 170.9 500.3 223.2c210.5 61 430.8 49 636.6-16.6V0z'/>
<path fill-opacity='.7' d='M454.9 86.3C600.7 177 751.6 269.3 924.1 325c208.6 67.4 431.3 60.8 637.9-5.3c12.8-4.1 25.4-8.4 38.1-12.9V0H288.1c56 21.3 108.7 50.6 159.7 82C450.2 83.4 452.5 84.9 454.9 86.3z'/>
<path fill-opacity='.8' d='M1600 0H498c118.1 85.8 243.5 164.5 386.8 216.2c191.8 69.2 400 74.7 595 21.1c40.8-11.2 81.1-25.2 120.3-41.7V0z'/>
<path fill-opacity='.9' d='M1397.5 154.8c47.2-10.6 93.6-25.3 138.6-43.8c21.7-8.9 43-18.8 63.9-29.5V0H643.4c62.9 41.7 129.7 78.2 202.1 107.4C1020.4 178.1 1214.2 196.1 1397.5 154.8z'/>
<path fill-opacity='.9' d='M1315.3 72.4c75.3-12.6 148.9-37.1 216.8-72.4h-723C966.8 71 1144.7 101 1315.3 72.4z'/>
</g>
</svg>
";
	
	public const string LiquidCheeseDarkStyle = "background-color: unset;";
	public const string LiquidCheeseDark =
@"
<svg xmlns='http://www.w3.org/2000/svg' width='100%' height='100%' viewBox='0 0 1600 800'>
<g fill='dimgray'>
<path fill-opacity='.0066' d='M486 705.8c-109.3-21.8-223.4-32.2-335.3-19.4C99.5 692.1 49 703 0 719.8V800h843.8c-115.9-33.2-230.8-68.1-347.6-92.2C492.8 707.1 489.4 706.5 486 705.8z'/>
<path fill-opacity='.04' d='M1600 0H0v719.8c49-16.8 99.5-27.8 150.7-33.5c111.9-12.7 226-2.4 335.3 19.4c3.4 0.7 6.8 1.4 10.2 2c116.8 24 231.7 59 347.6 92.2H1600V0z'/>
<path fill-opacity='.04' d='M478.4 581c3.2 0.8 6.4 1.7 9.5 2.5c196.2 52.5 388.7 133.5 593.5 176.6c174.2 36.6 349.5 29.2 518.6-10.2V0H0v574.9c52.3-17.6 106.5-27.7 161.1-30.9C268.4 537.4 375.7 554.2 478.4 581z'/>
<path fill-opacity='.0433' d='M0 0v429.4c55.6-18.4 113.5-27.3 171.4-27.7c102.8-0.8 203.2 22.7 299.3 54.5c3 1 5.9 2 8.9 3c183.6 62 365.7 146.1 562.4 192.1c186.7 43.7 376.3 34.4 557.9-12.6V0H0z'/>
<path fill-opacity='.0466' d='M181.8 259.4c98.2 6 191.9 35.2 281.3 72.1c2.8 1.1 5.5 2.3 8.3 3.4c171 71.6 342.7 158.5 531.3 207.7c198.8 51.8 403.4 40.8 597.3-14.8V0H0v283.2C59 263.6 120.6 255.7 181.8 259.4z'/>
<path fill-opacity='.05' d='M1600 0H0v136.3c62.3-20.9 127.7-27.5 192.2-19.2c93.6 12.1 180.5 47.7 263.3 89.6c2.6 1.3 5.1 2.6 7.7 3.9c158.4 81.1 319.7 170.9 500.3 223.2c210.5 61 430.8 49 636.6-16.6V0z'/>
<path fill-opacity='.0533' d='M454.9 86.3C600.7 177 751.6 269.3 924.1 325c208.6 67.4 431.3 60.8 637.9-5.3c12.8-4.1 25.4-8.4 38.1-12.9V0H288.1c56 21.3 108.7 50.6 159.7 82C450.2 83.4 452.5 84.9 454.9 86.3z'/>
<path fill-opacity='.0566' d='M1600 0H498c118.1 85.8 243.5 164.5 386.8 216.2c191.8 69.2 400 74.7 595 21.1c40.8-11.2 81.1-25.2 120.3-41.7V0z'/>
<path fill-opacity='.06' d='M1397.5 154.8c47.2-10.6 93.6-25.3 138.6-43.8c21.7-8.9 43-18.8 63.9-29.5V0H643.4c62.9 41.7 129.7 78.2 202.1 107.4C1020.4 178.1 1214.2 196.1 1397.5 154.8z'/>
<path fill-opacity='.0644' d='M1315.3 72.4c75.3-12.6 148.9-37.1 216.8-72.4h-723C966.8 71 1144.7 101 1315.3 72.4z'/>
</g>
</svg>
";

	#endregion

	#region Large Triangles

	public const string LargeTrianglesXsAndSmStyle = "background-size: unset;";
	public const string LargeTrianglesStyle = "background-size: cover !important;";
	public const string LargeTriangles =
@"
<svg xmlns='http://www.w3.org/2000/svg' width='686' height='571.7' viewBox='0 0 1080 900'>
<g fill-opacity='0.1'>
<polygon fill='#444' points='90 150 0 300 180 300'/>
<polygon points='90 150 180 0 0 0'/>
<polygon fill='#AAA' points='270 150 360 0 180 0'/>
<polygon fill='#DDD' points='450 150 360 300 540 300'/>
<polygon fill='#999' points='450 150 540 0 360 0'/>
<polygon points='630 150 540 300 720 300'/>
<polygon fill='#DDD' points='630 150 720 0 540 0'/>
<polygon fill='#444' points='810 150 720 300 900 300'/>
<polygon fill='#FFF' points='810 150 900 0 720 0'/>
<polygon fill='#DDD' points='990 150 900 300 1080 300'/>
<polygon fill='#444' points='990 150 1080 0 900 0'/>
<polygon fill='#DDD' points='90 450 0 600 180 600'/>
<polygon points='90 450 180 300 0 300'/>
<polygon fill='#666' points='270 450 180 600 360 600'/>
<polygon fill='#AAA' points='270 450 360 300 180 300'/>
<polygon fill='#DDD' points='450 450 360 600 540 600'/>
<polygon fill='#999' points='450 450 540 300 360 300'/>
<polygon fill='#999' points='630 450 540 600 720 600'/>
<polygon fill='#FFF' points='630 450 720 300 540 300'/>
<polygon points='810 450 720 600 900 600'/>
<polygon fill='#DDD' points='810 450 900 300 720 300'/>
<polygon fill='#AAA' points='990 450 900 600 1080 600'/>
<polygon fill='#444' points='990 450 1080 300 900 300'/>
<polygon fill='#222' points='90 750 0 900 180 900'/>
<polygon points='270 750 180 900 360 900'/>
<polygon fill='#DDD' points='270 750 360 600 180 600'/>
<polygon points='450 750 540 600 360 600'/>
<polygon points='630 750 540 900 720 900'/>
<polygon fill='#444' points='630 750 720 600 540 600'/>
<polygon fill='#AAA' points='810 750 720 900 900 900'/>
<polygon fill='#666' points='810 750 900 600 720 600'/>
<polygon fill='#999' points='990 750 900 900 1080 900'/>
<polygon fill='#999' points='180 0 90 150 270 150'/>
<polygon fill='#444' points='360 0 270 150 450 150'/>
<polygon fill='#FFF' points='540 0 450 150 630 150'/>
<polygon points='900 0 810 150 990 150'/>
<polygon fill='#222' points='0 300 -90 450 90 450'/>
<polygon fill='#FFF' points='0 300 90 150 -90 150'/>
<polygon fill='#FFF' points='180 300 90 450 270 450'/>
<polygon fill='#666' points='180 300 270 150 90 150'/>
<polygon fill='#222' points='360 300 270 450 450 450'/>
<polygon fill='#FFF' points='360 300 450 150 270 150'/>
<polygon fill='#444' points='540 300 450 450 630 450'/>
<polygon fill='#222' points='540 300 630 150 450 150'/>
<polygon fill='#AAA' points='720 300 630 450 810 450'/>
<polygon fill='#666' points='720 300 810 150 630 150'/>
<polygon fill='#FFF' points='900 300 810 450 990 450'/>
<polygon fill='#999' points='900 300 990 150 810 150'/>
<polygon points='0 600 -90 750 90 750'/>
<polygon fill='#666' points='0 600 90 450 -90 450'/>
<polygon fill='#AAA' points='180 600 90 750 270 750'/>
<polygon fill='#444' points='180 600 270 450 90 450'/>
<polygon fill='#444' points='360 600 270 750 450 750'/>
<polygon fill='#999' points='360 600 450 450 270 450'/>
<polygon fill='#666' points='540 600 630 450 450 450'/>
<polygon fill='#222' points='720 600 630 750 810 750'/>
<polygon fill='#FFF' points='900 600 810 750 990 750'/>
<polygon fill='#222' points='900 600 990 450 810 450'/>
<polygon fill='#DDD' points='0 900 90 750 -90 750'/>
<polygon fill='#444' points='180 900 270 750 90 750'/>
<polygon fill='#FFF' points='360 900 450 750 270 750'/>
<polygon fill='#AAA' points='540 900 630 750 450 750'/>
<polygon fill='#FFF' points='720 900 810 750 630 750'/>
<polygon fill='#222' points='900 900 990 750 810 750'/>
<polygon fill='#222' points='1080 300 990 450 1170 450'/>
<polygon fill='#FFF' points='1080 300 1170 150 990 150'/>
<polygon points='1080 600 990 750 1170 750'/>
<polygon fill='#666' points='1080 600 1170 450 990 450'/>
<polygon fill='#DDD' points='1080 900 1170 750 990 750'/>
</g>
</svg>
";

	#endregion

	#region Sun Tornado

	public const string SunTornado =
@"
<svg xmlns='http://www.w3.org/2000/svg' viewBox='0 0 2000 1500'>
<defs>
<radialGradient id='a' gradientUnits='objectBoundingBox'>
<stop offset='0' stop-color='dimgray' stop-opacity='.005'/>
<stop offset='1' stop-color='dimgray' stop-opacity='.03'/>
</radialGradient>
<linearGradient id='b' gradientUnits='userSpaceOnUse' x1='0' y1='750' x2='1550' y2='750'>
<stop offset='0' stop-color='dimgray' stop-opacity='0'/>
<stop offset='1' stop-color='dimgray' stop-opacity='.05'/>
</linearGradient>
<path id='s' fill='url(#b)' d='M1549.2 51.6c-5.4 99.1-20.2 197.6-44.2 293.6c-24.1 96-57.4 189.4-99.3 278.6c-41.9 89.2-92.4 174.1-150.3 253.3c-58 79.2-123.4 152.6-195.1 219c-71.7 66.4-149.6 125.8-232.2 177.2c-82.7 51.4-170.1 94.7-260.7 129.1c-90.6 34.4-184.4 60-279.5 76.3C192.6 1495 96.1 1502 0 1500c96.1-2.1 191.8-13.3 285.4-33.6c93.6-20.2 185-49.5 272.5-87.2c87.6-37.7 171.3-83.8 249.6-137.3c78.4-53.5 151.5-114.5 217.9-181.7c66.5-67.2 126.4-140.7 178.6-218.9c52.3-78.3 96.9-161.4 133-247.9c36.1-86.5 63.8-176.2 82.6-267.6c18.8-91.4 28.6-184.4 29.6-277.4c0.3-27.6 23.2-48.7 50.8-48.4s49.5 21.8 49.2 49.5c0 0.7 0 1.3-0.1 2L1549.2 51.6z'/>
<g id='g'>
<use href='#s' transform='scale(0.12) rotate(60)'/>
<use href='#s' transform='scale(0.2) rotate(10)'/>
<use href='#s' transform='scale(0.25) rotate(40)'/>
<use href='#s' transform='scale(0.3) rotate(-20)'/>
<use href='#s' transform='scale(0.4) rotate(-30)'/>
<use href='#s' transform='scale(0.5) rotate(20)'/>
<use href='#s' transform='scale(0.6) rotate(60)'/>
<use href='#s' transform='scale(0.7) rotate(10)'/>
<use href='#s' transform='scale(0.835) rotate(-40)'/>
<use href='#s' transform='scale(0.9) rotate(40)'/>
<use href='#s' transform='scale(1.05) rotate(25)'/>
<use href='#s' transform='scale(1.2) rotate(8)'/>
<use href='#s' transform='scale(1.333) rotate(-60)'/>
<use href='#s' transform='scale(1.45) rotate(-30)'/>
<use href='#s' transform='scale(1.6) rotate(10)'/>
</g>
</defs>
<g transform=''>
<g transform=''>
<circle fill='url(#a)' r='3000'/>
<g opacity='0.5'>
<circle fill='url(#a)' r='2000'/>
<circle fill='url(#a)' r='1800'/>
<circle fill='url(#a)' r='1700'/>
<circle fill='url(#a)' r='1651'/>
<circle fill='url(#a)' r='1450'/>
<circle fill='url(#a)' r='1250'/>
<circle fill='url(#a)' r='1175'/>
<circle fill='url(#a)' r='900'/>
<circle fill='url(#a)' r='750'/>
<circle fill='url(#a)' r='500'/>
<circle fill='url(#a)' r='380'/>
<circle fill='url(#a)' r='250'/>
</g>
<g transform=''>
<use href='#g' transform='rotate(10)'/>
<use href='#g' transform='rotate(120)'/>
<use href='#g' transform='rotate(240)'/>
</g>
<circle fill-opacity='0' fill='url(#a)' r='3000'/>
</g>
</g>
</svg>
";
//	public const string SunTornado =
//@"
//<svg xmlns='http://www.w3.org/2000/svg' viewBox='0 0 2000 1500'>
//<defs>
//<radialGradient id='a' gradientUnits='objectBoundingBox'>
//<stop offset='0' stop-color='dimgray' stop-opacity='.005'/>
//<stop offset='1' stop-color='dimgray' stop-opacity='.03'/>
//</radialGradient>
//<linearGradient id='b' gradientUnits='userSpaceOnUse' x1='0' y1='750' x2='1550' y2='750'>
//<stop offset='0' stop-color='dimgray' stop-opacity='0'/>
//<stop offset='1' stop-color='dimgray' stop-opacity='.05'/>
//</linearGradient>
//<path id='s' fill='url(#b)' d='M1549.2 51.6c-5.4 99.1-20.2 197.6-44.2 293.6c-24.1 96-57.4 189.4-99.3 278.6c-41.9 89.2-92.4 174.1-150.3 253.3c-58 79.2-123.4 152.6-195.1 219c-71.7 66.4-149.6 125.8-232.2 177.2c-82.7 51.4-170.1 94.7-260.7 129.1c-90.6 34.4-184.4 60-279.5 76.3C192.6 1495 96.1 1502 0 1500c96.1-2.1 191.8-13.3 285.4-33.6c93.6-20.2 185-49.5 272.5-87.2c87.6-37.7 171.3-83.8 249.6-137.3c78.4-53.5 151.5-114.5 217.9-181.7c66.5-67.2 126.4-140.7 178.6-218.9c52.3-78.3 96.9-161.4 133-247.9c36.1-86.5 63.8-176.2 82.6-267.6c18.8-91.4 28.6-184.4 29.6-277.4c0.3-27.6 23.2-48.7 50.8-48.4s49.5 21.8 49.2 49.5c0 0.7 0 1.3-0.1 2L1549.2 51.6z'/>
//<g id='g'>
//<use href='#s' transform='scale(0.12) rotate(60)'/>
//<use href='#s' transform='scale(0.2) rotate(10)'/>
//<use href='#s' transform='scale(0.25) rotate(40)'/>
//<use href='#s' transform='scale(0.3) rotate(-20)'/>
//<use href='#s' transform='scale(0.4) rotate(-30)'/>
//<use href='#s' transform='scale(0.5) rotate(20)'/>
//<use href='#s' transform='scale(0.6) rotate(60)'/>
//<use href='#s' transform='scale(0.7) rotate(10)'/>
//<use href='#s' transform='scale(0.835) rotate(-40)'/>
//<use href='#s' transform='scale(0.9) rotate(40)'/>
//<use href='#s' transform='scale(1.05) rotate(25)'/>
//<use href='#s' transform='scale(1.2) rotate(8)'/>
//<use href='#s' transform='scale(1.333) rotate(-60)'/>
//<use href='#s' transform='scale(1.45) rotate(-30)'/>
//<use href='#s' transform='scale(1.6) rotate(10)'/>
//</g>
//</defs>
//<g transform=''>
//<g transform=''>
//<circle fill='url(#a)' r='3000'/>
//<g opacity='0.5'>
//<circle fill='url(#a)' r='2000'/>
//<circle fill='url(#a)' r='1800'/>
//<circle fill='url(#a)' r='1700'/>
//<circle fill='url(#a)' r='1651'/>
//<circle fill='url(#a)' r='1450'/>
//<circle fill='url(#a)' r='1250'/>
//<circle fill='url(#a)' r='1175'/>
//<circle fill='url(#a)' r='900'/>
//<circle fill='url(#a)' r='750'/>
//<circle fill='url(#a)' r='500'/>
//<circle fill='url(#a)' r='380'/>
//<circle fill='url(#a)' r='250'/>
//</g>
//<g transform=''>
//<use href='#g' transform='rotate(10)'/>
//<use href='#g' transform='rotate(120)'/>
//<use href='#g' transform='rotate(240)'/>
//</g>
//<circle fill-opacity='0' fill='url(#a)' r='3000'/>
//</g>
//</g>
//</svg>
//";

	#endregion

	#region Fuzzy Gradient

	public const string FuzzyGradientLight =
@"
<svg id='visual' viewBox='0 0 960 540' xmlns='http://www.w3.org/2000/svg' xmlns:xlink='http://www.w3.org/1999/xlink' version='1.1'>
<defs>
<filter id='blur1' x='-10%' y='-10%' width='120%' height='120%'>
<feFlood flood-opacity='0' result='BackgroundImageFix'/>
<feBlend mode='normal' in='SourceGraphic' in2='BackgroundImageFix' result='shape'/>
<feGaussianBlur stdDeviation='163' result='effect1_foregroundBlur'/>
</filter>
</defs>
<g filter='url(#blur1)' fill='dimgray'>
<circle cx='167' cy='135' fill-opacity='0' r='363'/>
<circle cx='954' cy='488' fill-opacity='.1' r='363'/>
<circle cx='695' cy='230' fill-opacity='0' r='363'/>
<circle cx='393' cy='447' fill-opacity='0' r='363'/>
<circle cx='146' cy='329' fill-opacity='.1' r='363'/>
<circle cx='557' cy='81' fill-opacity='0' r='363'/>
</g>
</svg>
";

	public const string FuzzyGradientDark =
@"
<svg viewBox='0 0 960 540' xmlns='http://www.w3.org/2000/svg' xmlns:xlink='http://www.w3.org/1999/xlink' version='1.1'>
<defs>
<filter id='blur1' x='-10%' y='-10%' width='120%' height='120%'>
<feFlood flood-opacity='0' result='BackgroundImageFix'/>
<feBlend mode='normal' in='SourceGraphic' in2='BackgroundImageFix' result='shape'/>
<feGaussianBlur stdDeviation='163' result='effect1_foregroundBlur'/>
</filter>
</defs>
<g filter='url(#blur1)' fill='dimgray'>
<circle cx='167' cy='135' fill-opacity='.08' r='363'/>
<circle cx='954' cy='488' fill-opacity='0' r='363'/>
<circle cx='695' cy='230' fill-opacity='.08' r='363'/>
<circle cx='393' cy='447' fill-opacity='.08' r='363'/>
<circle cx='146' cy='329' fill-opacity='0' r='363'/>
<circle cx='557' cy='81' fill-opacity='.08' r='363'/>
</g>
</svg>
";

	#endregion

	#region Radial Gradient

	public const string RadialGradientLightStyle = "background-color: white;";
	public const string RadialGradientLight =
@"
<svg xmlns='http://www.w3.org/2000/svg' version='1.1' xmlns:xlink='http://www.w3.org/1999/xlink' preserveAspectRatio='none' viewBox='0 0 1440 560'>
<rect width='1440' height='560' x='0' y='0' fill='url(#a)' />
<defs>
<radialGradient cx='40%' cy='100%' r='915' gradientUnits='userSpaceOnUse' id='a'>
<stop stop-color='dimgray' stop-opacity='0.3' offset='0' />
<stop stop-color='dimgray' stop-opacity='0.06' offset='0.6' />
<stop stop-color='dimgray' stop-opacity='0' offset='1' />
</radialGradient>
</defs>
</svg>
";

	public const string RadialGradientDarkStyle = "background-color: unset;";
	public const string RadialGradientDark =
@"
<svg xmlns='http://www.w3.org/2000/svg' version='1.1' xmlns:xlink='http://www.w3.org/1999/xlink' preserveAspectRatio='none' viewBox='0 0 1440 560'>
<rect width='1440' height='560' x='0' y='0' fill='url(#a)' />
<defs>
<radialGradient cx='40%' cy='0%' r='915' gradientUnits='userSpaceOnUse' id='a'>
<stop stop-color='dimgray' stop-opacity='0.4' offset='0' />
<stop stop-color='dimgray' stop-opacity='0.07' offset='0.6' />
<stop stop-color='dimgray' stop-opacity='0' offset='1' />
</radialGradient>
</defs>
</svg>
";

	#endregion

}
