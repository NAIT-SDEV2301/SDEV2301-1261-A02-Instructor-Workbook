using System;
using System.Collections.Generic;
using System.Text;

namespace MauiBlazorIntro
{
    public static class ConfirmationBridge
    {
        public static event Action<bool>? ConfirmationChanged;

        public static void Publish(bool result)
        {
            ConfirmationChanged?.Invoke(result);
        }
    }
}
