assembly otwieram chodze po typach i robie instancje:

public static void ValidateAssembly(Assembly assembly)
{
    var typess = assembly.GetTypes().Where(x => x.IsSubclassOf(typeof(SharpOptions)) && !x.IsAbstract);
    var errors = new List<SharpArgsException>() { };
    foreach (var t in typess)
    {
        var instance = (SharpOptions)Activator.CreateInstance(t)!;

        try
        {
            instance.ValidateModel();
        }
        catch (SharpArgsException e)
        {
            errors.Add(e);
        }
    }

    if (errors.Any())
    {
        throw new AggregateException(errors);
    }
    
}


Attribute:
[System.AttributeUsage(System.AttributeTargets.Property , AllowMultiple = false) ]
public class OptionAttribute : System.Attribute


var tryParse = prop.PropertyType.GetMethod("TryParse",
    new[] { typeof(string), typeof(IFormatProvider), prop.PropertyType.MakeByRefType() });


bool implementsIParsable = prop.PropertyType.GetInterfaces()
    .Any(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IParsable<>));

