using Microsoft.Extensions.DependencyInjection;
using Microsoft.Playwright;

using System.Collections.Generic;

using Zero.Core.Attribute;

namespace SportHub.Domain.Context;

[Inject(OptionsLifetime = ServiceLifetime.Singleton)]
public class ClientContext
{
    public long ClientId { get; set; }


    public IPlaywright? Playwright { get; set; }

    public IBrowser? EdgeBrowser { get; set; }

    public long? CurrentTaskId { get; set; }

    public bool IsConnected { get; set; }
}
