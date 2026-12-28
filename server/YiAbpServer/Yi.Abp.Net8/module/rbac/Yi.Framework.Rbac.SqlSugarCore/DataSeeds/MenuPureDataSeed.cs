using Volo.Abp.Data;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Guids;
using Yi.Framework.Rbac.Domain.Entities;
using Yi.Framework.Rbac.Domain.Shared.Enums;
using Yi.Framework.SqlSugarCore.Abstractions;

namespace Yi.Framework.Rbac.SqlSugarCore.DataSeeds
{
    public class MenuPureDataSeed : IDataSeedContributor, ITransientDependency
    {
        private readonly ISqlSugarRepository<MenuAggregateRoot> _repository;
        private readonly IGuidGenerator _guidGenerator;

        public MenuPureDataSeed(ISqlSugarRepository<MenuAggregateRoot> repository, IGuidGenerator guidGenerator)
        {
            _repository = repository;
            _guidGenerator = guidGenerator;
        }

        public async Task SeedAsync(DataSeedContext context)
        {
            if (!await _repository.IsAnyAsync(x => x.MenuName == "服务托管" && x.MenuSource == MenuSourceEnum.Pure))
            {
                await _repository.InsertManyAsync(GetServiceKeeperMenus());
            }

            if (!await _repository.IsAnyAsync(x => x.MenuName == "系统管理" && x.MenuSource == MenuSourceEnum.Pure))
            {
                await _repository.InsertManyAsync(GetSystemMenus());
            }
        }

        private List<MenuAggregateRoot> GetServiceKeeperMenus()
        {
            var entities = new List<MenuAggregateRoot>();

            var keeperRoot = new MenuAggregateRoot(_guidGenerator.Create(), Guid.Empty)
            {
                MenuName = "服务托管",
                MenuType = MenuTypeEnum.Catalogue,
                Router = "/keeper",
                MenuIcon = "ri:server-line",
                OrderNum = 10
            };
            entities.Add(keeperRoot);

            var servicesMenu = new MenuAggregateRoot(_guidGenerator.Create(), keeperRoot.Id)
            {
                MenuName = "服务管理",
                PermissionCode = "keeper:service:list",
                MenuType = MenuTypeEnum.Menu,
                Router = "/keeper/services",
                Component = "keeper/services/index",
                RouterName = "KeeperServices",
                MenuIcon = "ri:apps-2-line",
                OrderNum = 1
            };
            entities.Add(servicesMenu);

            entities.Add(new MenuAggregateRoot(_guidGenerator.Create(), servicesMenu.Id)
            {
                MenuName = "服务新增",
                PermissionCode = "keeper:service:add",
                MenuType = MenuTypeEnum.Component,
                OrderNum = 100
            });
            entities.Add(new MenuAggregateRoot(_guidGenerator.Create(), servicesMenu.Id)
            {
                MenuName = "服务修改",
                PermissionCode = "keeper:service:edit",
                MenuType = MenuTypeEnum.Component,
                OrderNum = 99
            });
            entities.Add(new MenuAggregateRoot(_guidGenerator.Create(), servicesMenu.Id)
            {
                MenuName = "服务删除",
                PermissionCode = "keeper:service:remove",
                MenuType = MenuTypeEnum.Component,
                OrderNum = 98
            });
            entities.Add(new MenuAggregateRoot(_guidGenerator.Create(), servicesMenu.Id)
            {
                MenuName = "服务控制",
                PermissionCode = "keeper:service:control",
                MenuType = MenuTypeEnum.Component,
                OrderNum = 97
            });

            ApplyDefaults(entities);
            return entities;
        }

        private List<MenuAggregateRoot> GetSystemMenus()
        {
            var entities = new List<MenuAggregateRoot>();

            var system = new MenuAggregateRoot(_guidGenerator.Create(), Guid.Empty)
            {
                MenuName = "系统管理",
                MenuType = MenuTypeEnum.Catalogue,
                Router = "/system",
                MenuIcon = "ri:settings-3-line",
                OrderNum = 100
            };
            entities.Add(system);

            // 用户管理
            var user = new MenuAggregateRoot(_guidGenerator.Create(), system.Id)
            {
                MenuName = "用户管理",
                PermissionCode = "system:user:list",
                MenuType = MenuTypeEnum.Menu,
                Router = "/system/user/index",
                Component = "system/user/index",
                MenuIcon = "ri:admin-line",
                OrderNum = 100,
                RouterName = "SystemUser"
            };
            entities.Add(user);

            foreach (var (name, code) in new[]
            {
                ("用户查询", "system:user:query"),
                ("用户新增", "system:user:add"),
                ("用户修改", "system:user:edit"),
                ("用户删除", "system:user:remove"),
                ("重置密码", "system:user:resetPwd")
            })
            {
                entities.Add(new MenuAggregateRoot(_guidGenerator.Create(), user.Id)
                {
                    MenuName = name,
                    PermissionCode = code,
                    MenuType = MenuTypeEnum.Component,
                    OrderNum = 100
                });
            }

            // 角色管理
            var role = new MenuAggregateRoot(_guidGenerator.Create(), system.Id)
            {
                MenuName = "角色管理",
                PermissionCode = "system:role:list",
                MenuType = MenuTypeEnum.Menu,
                Router = "/system/role/index",
                Component = "system/role/index",
                MenuIcon = "ri:admin-fill",
                OrderNum = 99,
                RouterName = "SystemRole"
            };
            entities.Add(role);

            foreach (var (name, code) in new[]
            {
                ("角色查询", "system:role:query"),
                ("角色新增", "system:role:add"),
                ("角色修改", "system:role:edit"),
                ("角色删除", "system:role:remove")
            })
            {
                entities.Add(new MenuAggregateRoot(_guidGenerator.Create(), role.Id)
                {
                    MenuName = name,
                    PermissionCode = code,
                    MenuType = MenuTypeEnum.Component,
                    OrderNum = 100
                });
            }

            // 菜单管理
            var menu = new MenuAggregateRoot(_guidGenerator.Create(), system.Id)
            {
                MenuName = "菜单管理",
                PermissionCode = "system:menu:list",
                MenuType = MenuTypeEnum.Menu,
                Router = "/system/menu/index",
                Component = "system/menu/index",
                MenuIcon = "ep:menu",
                OrderNum = 98,
                RouterName = "SystemMenu"
            };
            entities.Add(menu);

            foreach (var (name, code) in new[]
            {
                ("菜单查询", "system:menu:query"),
                ("菜单新增", "system:menu:add"),
                ("菜单修改", "system:menu:edit"),
                ("菜单删除", "system:menu:remove")
            })
            {
                entities.Add(new MenuAggregateRoot(_guidGenerator.Create(), menu.Id)
                {
                    MenuName = name,
                    PermissionCode = code,
                    MenuType = MenuTypeEnum.Component,
                    OrderNum = 100
                });
            }

            // 部门管理
            var dept = new MenuAggregateRoot(_guidGenerator.Create(), system.Id)
            {
                MenuName = "部门管理",
                PermissionCode = "system:dept:list",
                MenuType = MenuTypeEnum.Menu,
                Router = "/system/dept/index",
                Component = "system/dept/index",
                MenuIcon = "ri:git-branch-line",
                OrderNum = 97,
                RouterName = "SystemDept"
            };
            entities.Add(dept);

            foreach (var (name, code) in new[]
            {
                ("部门查询", "system:dept:query"),
                ("部门新增", "system:dept:add"),
                ("部门修改", "system:dept:edit"),
                ("部门删除", "system:dept:remove")
            })
            {
                entities.Add(new MenuAggregateRoot(_guidGenerator.Create(), dept.Id)
                {
                    MenuName = name,
                    PermissionCode = code,
                    MenuType = MenuTypeEnum.Component,
                    OrderNum = 100
                });
            }

            // 操作审计日志
            var audit = new MenuAggregateRoot(_guidGenerator.Create(), system.Id)
            {
                MenuName = "操作日志",
                PermissionCode = "monitor:operlog:list",
                MenuType = MenuTypeEnum.Menu,
                Router = "/system/audit/index",
                Component = "system/audit/index",
                MenuIcon = "ri:history-fill",
                OrderNum = 96,
                RouterName = "Audit"
            };
            entities.Add(audit);

            ApplyDefaults(entities);
            return entities;
        }

        private static void ApplyDefaults(List<MenuAggregateRoot> entities)
        {
            entities.ForEach(m =>
            {
                m.IsDeleted = false;
                m.State = true;
                m.MenuSource = MenuSourceEnum.Pure;
                m.IsShow = true;
                m.IsCache = true;
            });
        }
    }
}
