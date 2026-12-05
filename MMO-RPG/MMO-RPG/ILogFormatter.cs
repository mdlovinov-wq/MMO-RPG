using System;

namespace MMO_RPG
{
    internal interface ILogFormatter
    {

        string Format(LogEvent logEvent);

    }
}
