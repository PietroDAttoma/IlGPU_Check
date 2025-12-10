using ILGPU;
using ILGPU.Runtime;

using var context = Context.CreateDefault();
foreach (var device in context)
{
    Console.WriteLine($"Device: {device.Name}, Type: {device.AcceleratorType}");
}