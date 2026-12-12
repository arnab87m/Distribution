declare @startcnt int
declare @endcnt int
declare @invno int
declare @area int
set @area=2
set @startcnt= (select min(id) from [dbo].[MilkDemand] where [datetime] >= cast('2016-01-01' as date) and [datetime] <= cast('2017-03-31' as date) and AreaId=@area)
set @endcnt= (select max(id) from [dbo].[MilkDemand] where [datetime] >= cast('2016-01-01' as date) and [datetime] <= cast('2017-03-31' as date) and AreaId=@area)
set @invno=1

while(@startcnt<=@endcnt)
begin

declare @chkMilkDemand int
set @chkMilkDemand=(select top 1 id from MilkDemand where id=@startcnt and [datetime] >= cast('2016-01-01' as date) and [datetime] <= cast('2017-03-31' as date) and AreaId=@area)
if(@chkMilkDemand is not null)
	begin

		update MilkDemand set InvoiceNo=@invno where id=@startcnt
		set @invno=@invno+1
		
	end
	set @startcnt=@startcnt+1
end 
