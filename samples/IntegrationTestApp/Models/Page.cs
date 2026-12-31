using System;
using Mjonir.Controls;

namespace IntegrationTestApp.Models;

internal record Page(string Name, Func<Control> CreateContent);
