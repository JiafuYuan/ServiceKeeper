var __async = (__this, __arguments, generator) => {
  return new Promise((resolve, reject) => {
    var fulfilled = (value) => {
      try {
        step(generator.next(value));
      } catch (e2) {
        reject(e2);
      }
    };
    var rejected = (value) => {
      try {
        step(generator.throw(value));
      } catch (e2) {
        reject(e2);
      }
    };
    var step = (x2) => x2.done ? resolve(x2.value) : Promise.resolve(x2.value).then(fulfilled, rejected);
    step((generator = generator.apply(__this, __arguments)).next());
  });
};
import { d as A, n as B, u as N, q as h, ad as c, ai as R, ao as q, h as p, i as t, r as n, o as r, e, b as a, f as l, g as b, U as x, c as z, R as D, Q as O, V as k, a5 as U, S as F, a1 as P, a2 as E, _ as K, __tla as __tla_0 } from "./index-BcuqSTbG.js";
import { d as L, R as C, _ as Q, __tla as __tla_1 } from "./index-DtkuQEjK.js";
import { _ as j, __tla as __tla_2 } from "./Profile.vue_vue_type_script_setup_true_lang-BykmVwMm.js";
import G, { __tla as __tla_3 } from "./AccountManagement-DBa9MT9H.js";
import { u as J, __tla as __tla_4 } from "./useDataThemeChange-qrXSNipq.js";
import { g as W, u as X, __tla as __tla_5 } from "./file-DyWA4xY_.js";
import { g as Y, __tla as __tla_6 } from "./user-auy1g6aJ.js";
import { __tla as __tla_7 } from "./file-Bn0Ym8EN.js";
import "./upload-line-ClmDKJCy.js";
import { __tla as __tla_8 } from "./epTheme-DhxRwJLO.js";
let ge;
let __tla = Promise.all([
  (() => {
    try {
      return __tla_0;
    } catch (e2) {
    }
  })(),
  (() => {
    try {
      return __tla_1;
    } catch (e2) {
    }
  })(),
  (() => {
    try {
      return __tla_2;
    } catch (e2) {
    }
  })(),
  (() => {
    try {
      return __tla_3;
    } catch (e2) {
    }
  })(),
  (() => {
    try {
      return __tla_4;
    } catch (e2) {
    }
  })(),
  (() => {
    try {
      return __tla_5;
    } catch (e2) {
    }
  })(),
  (() => {
    try {
      return __tla_6;
    } catch (e2) {
    }
  })(),
  (() => {
    try {
      return __tla_7;
    } catch (e2) {
    }
  })(),
  (() => {
    try {
      return __tla_8;
    } catch (e2) {
    }
  })()
]).then(() => __async(void 0, null, function* () {
  let ee, ae, oe, te, ne, se, le, ce, re;
  ee = {
    width: 24,
    height: 24,
    body: '<path fill="currentColor" d="M20 22h-2v-2a3 3 0 0 0-3-3H9a3 3 0 0 0-3 3v2H4v-2a5 5 0 0 1 5-5h6a5 5 0 0 1 5 5v2Zm-8-9a6 6 0 1 1 0-12a6 6 0 0 1 0 12Zm0-2a4 4 0 1 0 0-8a4 4 0 0 0 0 8Z"/>'
  };
  ae = {
    width: 24,
    height: 24,
    body: '<path fill="currentColor" d="M21.008 3c.548 0 .992.445.992.993v16.014a1 1 0 0 1-.992.993H2.992A.993.993 0 0 1 2 20.007V3.993A1 1 0 0 1 2.992 3h18.016ZM20 5H4v14h16V5Zm-2 10v2H6v-2h12Zm-6-8v6H6V7h6Zm6 4v2h-4v-2h4Zm-8-2H8v2h2V9Zm8-2v2h-4V7h4Z"/>'
  };
  oe = (i) => (P("data-v-c91ba755"), i = i(), E(), i);
  te = {
    class: "flex items-center"
  };
  ne = oe(() => l("span", {
    class: "ml-2"
  }, "\u8FD4\u56DE", -1));
  se = {
    class: "flex items-center ml-8 mt-4 mb-4"
  };
  le = {
    class: "ml-4 flex flex-col max-w-[130px]"
  };
  ce = {
    class: "flex items-center z-10"
  };
  re = A({
    name: "AccountSettings",
    __name: "index",
    setup(i) {
      const _ = B(), V = N(), s = h(!c()), { $storage: Z } = R();
      q(() => {
        var _a;
        J().dataThemeChange((_a = Z.layout) == null ? void 0 : _a.overallStyle);
      });
      const u = h({
        icon: "",
        userName: "",
        nick: ""
      }), f = [
        {
          key: "profile",
          label: "\u4E2A\u4EBA\u4FE1\u606F",
          icon: ee,
          component: j
        },
        {
          key: "accountManagement",
          label: "\u8D26\u6237\u7BA1\u7406",
          icon: ae,
          component: G
        }
      ], w = typeof _.query.tab == "string" && f.some((m) => m.key === _.query.tab) ? _.query.tab : "profile", v = h(w);
      return Y().then((m) => {
        u.value = m.data.user;
      }), (m, d) => {
        const g = n("IconifyIconOffline"), y = n("el-menu-item"), I = n("el-avatar"), H = n("el-icon"), S = n("el-menu"), $ = n("el-aside"), M = n("el-main"), T = n("el-container");
        return r(), p(T, {
          class: "h-full"
        }, {
          default: t(() => [
            s.value ? (r(), p($, {
              key: 0,
              class: "pure-account-settings overflow-hidden px-2 dark:!bg-[var(--el-bg-color)] border-r-[1px] border-[var(--pure-border-color)]",
              width: e(c)() ? "180px" : "240px"
            }, {
              default: t(() => [
                a(S, {
                  "default-active": v.value,
                  class: "pure-account-settings-menu"
                }, {
                  default: t(() => [
                    a(y, {
                      class: "hover:!transition-all hover:!duration-200 hover:!text-base !h-[50px]",
                      onClick: d[0] || (d[0] = (o) => e(V).go(-1))
                    }, {
                      default: t(() => [
                        l("div", te, [
                          a(g, {
                            icon: e(L)
                          }, null, 8, [
                            "icon"
                          ]),
                          ne
                        ])
                      ]),
                      _: 1
                    }),
                    l("div", se, [
                      a(I, {
                        size: 48,
                        src: e(W)(u.value.icon, e(X))
                      }, null, 8, [
                        "src"
                      ]),
                      l("div", le, [
                        a(e(C), {
                          class: "font-bold !self-baseline"
                        }, {
                          default: t(() => [
                            b(x(u.value.nick), 1)
                          ]),
                          _: 1
                        }),
                        a(e(C), {
                          class: "!self-baseline",
                          type: "info"
                        }, {
                          default: t(() => [
                            b(x(u.value.nick), 1)
                          ]),
                          _: 1
                        })
                      ])
                    ]),
                    (r(), z(O, null, D(f, (o) => a(y, {
                      key: o.key,
                      index: o.key,
                      onClick: () => {
                        v.value = o.key, e(c)() && (s.value = !s.value);
                      }
                    }, {
                      default: t(() => [
                        l("div", ce, [
                          a(H, null, {
                            default: t(() => [
                              a(g, {
                                icon: o.icon
                              }, null, 8, [
                                "icon"
                              ])
                            ]),
                            _: 2
                          }, 1024),
                          l("span", null, x(o.label), 1)
                        ])
                      ]),
                      _: 2
                    }, 1032, [
                      "index",
                      "onClick"
                    ])), 64))
                  ]),
                  _: 1
                }, 8, [
                  "default-active"
                ])
              ]),
              _: 1
            }, 8, [
              "width"
            ])) : k("", true),
            a(M, null, {
              default: t(() => [
                e(c)() ? (r(), p(Q, {
                  key: 0,
                  class: "px-0",
                  "is-active": s.value,
                  onToggleClick: d[1] || (d[1] = (o) => s.value = !s.value)
                }, null, 8, [
                  "is-active"
                ])) : k("", true),
                (r(), p(U(f.find((o) => o.key === v.value).component), {
                  class: F([
                    !e(c)() && "ml-[120px]"
                  ])
                }, null, 8, [
                  "class"
                ]))
              ]),
              _: 1
            })
          ]),
          _: 1
        });
      };
    }
  });
  ge = K(re, [
    [
      "__scopeId",
      "data-v-c91ba755"
    ]
  ]);
}));
export {
  __tla,
  ge as default
};
