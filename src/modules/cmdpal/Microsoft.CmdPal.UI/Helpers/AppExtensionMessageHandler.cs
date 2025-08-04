// Copyright (c) Microsoft Corporation
// The Microsoft Corporation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.Messaging;
using Microsoft.CmdPal.Core.ViewModels.ExtensionEventArgs;
using Microsoft.CmdPal.Core.ViewModels.Messages;
using Microsoft.CmdPal.UI.ViewModels;
using Microsoft.CommandPalette.Extensions;
using Microsoft.CommandPalette.Extensions.Toolkit;

namespace Microsoft.CmdPal.Core.ViewModels;

public class AppExtensionMessageHandler :
    IRecipient<BeginInvokeMessage>
{
    public AppExtensionMessageHandler()
    {
        WeakReferenceMessenger.Default.Register<BeginInvokeMessage>(this);
    }

    public void Receive(BeginInvokeMessage message)
    {
        CommandPaletteHost.Instance?.FireBeginInvokeEvent(new BeginInvokeEventArgs(message.Command));
    }
}
