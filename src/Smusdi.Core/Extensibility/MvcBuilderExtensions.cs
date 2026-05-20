using Microsoft.AspNetCore.Mvc;

namespace Smusdi.Core.Extensibility;

public static class MvcBuilderExtensions
{
    extension(IMvcBuilder mvcBuilder)
    {
        public IMvcBuilder AddParts(SmusdiOptions smusdiOptions)
        {
            foreach (var assembly in ScrutorHelpers.GetAllReferencedAssembliesWithTypeAssignableTo<ControllerBase>(smusdiOptions))
            {
                mvcBuilder.AddApplicationPart(assembly);
            }

            return mvcBuilder;
        }
    }
}
