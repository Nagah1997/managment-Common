using _4EPlatform.Application.Helpers;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4EPlatform.Application.Features.SettingsFeatures.SettingFilterFeature.Command.Post
{

    public class InsertSettingFilterColumnsDto
    {
        public bool IsVisible { get; set; }
        public int Index { get; set; }
        [PreventInjection]
        [PreventInjectionScript]
        [PreventInjectionCSV]

        public string NameAr { get; set; }
        [PreventInjection]
        [PreventInjectionScript]
        [PreventInjectionCSV]

        public string NameEn { get; set; }
    }
}
