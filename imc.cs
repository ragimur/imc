double pesoEmKg;
double alturaEmMetros;
double imc;

Console.WriteLine(" digite o peso");
pesoEmKg = Convert.ToDouble( Console.ReadLine() );
Console.WriteLine(" digite a altura");
alturaEmMetros = Convert.ToDouble(Console.ReadLine());

if (alturaEmMetros == 0)
{
    Console.WriteLine("A altura deve ser maior que zero.");
    return;
}
double alturaAoQuadrado = alturaEmMetros * alturaEmMetros;

imc = pesoEmKg /  alturaAoQuadrado;

double imcFormatado = Math.Round(imc, 2);

Console.WriteLine($"O IMC calculado e: {imcFormatado}");

if (imcFormatado <= 29.9)
{
    Console.WriteLine("Magro");
}
else
{
    Console.WriteLine("Obesidade");
}