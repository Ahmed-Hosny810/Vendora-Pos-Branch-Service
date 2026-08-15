using AutoMapper;
using Pos.BranchService.Application.Features.Branches.Commands.CreateCommand;
using Pos.BranchService.Application.Features.Branches.DTOS;
using Pos.BranchService.Application.Features.BranchOperatingHours.DTOS;
using Pos.BranchService.Application.Features.PosTerminals.DTOS;
using Pos.BranchService.Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Pos.BranchService.Application.Mappings
{
    public class GeneralProfile: Profile
    {
        public GeneralProfile()
        {
            CreateMap<Branch,BranchDto>();
            CreateMap<PosTerminal, PosTerminalDto>();
            CreateMap<BranchOperatingHour, BranchOperatingHourDto>();
        }
    }
}
