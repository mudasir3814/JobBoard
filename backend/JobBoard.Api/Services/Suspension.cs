using JobBoard.Api.Data;
using JobBoard.Api.DTOs;
using JobBoard.Api.Entities;
using JobBoard.Api.Interfaces;
using JobBoard.Api.FileStorage;
using Microsoft.EntityFrameworkCore;

namespace JobBoard.Api.Services;

public sealed partial class Moderation
{
    public static string Next(string role,string state,bool suspend)
    {
        Ordinary(role);
        if(state!=(suspend?"Active":"Suspended"))
            throw new BoardError(409,"state","Account state changed. Refresh before confirming.");
        return suspend?"Suspended":"Active";
    }

    public Task Suspend(Guid id)=>Change(id,true);
    public Task Reinstate(Guid id)=>Change(id,false);

    private async Task Change(Guid id,bool suspend)
    {
        await using var tx=await db.Database.BeginTransactionAsync();
        var (user,role)=await Lock(id);
        user.State=Next(role,user.State,suspend);
        user.SessionVersion++;
        await db.SaveChangesAsync();
        await tx.CommitAsync();
    }
}
