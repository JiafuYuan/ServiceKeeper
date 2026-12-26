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
    var step = (x) => x.done ? resolve(x.value) : Promise.resolve(x.value).then(fulfilled, rejected);
    step((generator = generator.apply(__this, __arguments)).next());
  });
};
import { d as F, u as L, q as h, v as w, A as T, w as U, c as R, h as S, V as z, b as t, i as e, r, j as W, o as v, Q as O, R as Q, e as i, f as a, U as c, P as $, a5 as q, g as o, __tla as __tla_0 } from "./index-WBEGKNeT.js";
import { u as _, __tla as __tla_1 } from "./hooks-CCAFwBPV.js";
import { g as G, a as H, __tla as __tla_2 } from "./service-BTCaQf2e.js";
let _e;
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
  })()
]).then(() => __async(void 0, null, function* () {
  let J, X, Y, Z, ee, te, le, se, ae, ne, oe, ie, re;
  J = {
    class: "p-1"
  };
  X = {
    class: "flex items-center justify-between"
  };
  Y = {
    class: "text-sm text-gray-500"
  };
  Z = {
    class: "text-3xl font-bold mt-2 mb-1"
  };
  ee = {
    class: "text-xs text-gray-400"
  };
  te = {
    class: "flex items-center justify-between"
  };
  le = a("span", {
    class: "font-semibold"
  }, "NSSM \u6258\u7BA1\u5F15\u64CE\u72B6\u6001", -1);
  se = {
    class: "font-mono text-xs break-all"
  };
  ae = a("span", {
    class: "font-semibold"
  }, "\u5FEB\u6377\u5165\u53E3", -1);
  ne = {
    class: "grid grid-cols-2 gap-3"
  };
  oe = a("div", {
    class: "mt-4 p-3 rounded bg-gray-50 dark:bg-gray-800 text-xs text-gray-500 leading-6"
  }, " ServiceKeeper \u57FA\u4E8E SQLite\uFF08WAL \u6A21\u5F0F\uFF09\u4E0E NSSM \u6784\u5EFA\uFF0C\u652F\u6301\u4F5C\u4E3A Windows Service \u96F6\u5916\u90E8\u4F9D\u8D56\u8FD0\u884C\u3002 ", -1);
  ie = {
    class: "flex items-center justify-between"
  };
  re = a("span", {
    class: "font-semibold"
  }, "\u6258\u7BA1\u670D\u52A1\u4E00\u89C8", -1);
  _e = F({
    name: "Welcome",
    __name: "index",
    setup(ce) {
      const f = L(), x = h(false), s = h(null), m = h([]), A = h(0), K = {
        Unknown: {
          label: "\u672A\u77E5",
          type: "info"
        },
        NotInstalled: {
          label: "\u672A\u5B89\u88C5",
          type: "info"
        },
        Stopped: {
          label: "\u5DF2\u505C\u6B62",
          type: "warning"
        },
        Starting: {
          label: "\u542F\u52A8\u4E2D",
          type: "primary"
        },
        Running: {
          label: "\u8FD0\u884C\u4E2D",
          type: "success"
        },
        Stopping: {
          label: "\u505C\u6B62\u4E2D",
          type: "warning"
        },
        Paused: {
          label: "\u5DF2\u6682\u505C",
          type: "warning"
        },
        Error: {
          label: "\u5F02\u5E38",
          type: "danger"
        }
      }, V = w(() => m.value.filter((u) => u.lastKnownStatus === "Running").length), j = w(() => m.value.filter((u) => u.lastKnownStatus === "Stopped" || u.lastKnownStatus === "NotInstalled").length), b = w(() => m.value.filter((u) => u.lastKnownStatus === "Error").length), D = w(() => [
        {
          title: "\u6258\u7BA1\u670D\u52A1\u603B\u6570",
          value: A.value,
          sub: "\u5DF2\u5728 ServiceKeeper \u7EB3\u7BA1",
          icon: "ri:server-line",
          color: "#409EFF",
          bg: "#ecf5ff"
        },
        {
          title: "\u8FD0\u884C\u4E2D\u670D\u52A1",
          value: V.value,
          sub: "\u72B6\u6001\u4E3A Running",
          icon: "ri:checkbox-circle-line",
          color: "#67C23A",
          bg: "#f0f9eb"
        },
        {
          title: "\u5DF2\u505C\u6B62 / \u672A\u5B89\u88C5",
          value: j.value,
          sub: "\u53EF\u524D\u5F80\u670D\u52A1\u7BA1\u7406\u6267\u884C\u5B89\u88C5\u6216\u542F\u52A8",
          icon: "ri:pause-circle-line",
          color: "#E6A23C",
          bg: "#fdf6ec"
        },
        {
          title: "\u5F02\u5E38\u72B6\u6001\u670D\u52A1",
          value: b.value,
          sub: b.value === 0 ? "\u5F53\u524D\u65E0\u5F02\u5E38\u670D\u52A1" : "\u8BF7\u53CA\u65F6\u6392\u67E5\u670D\u52A1\u65E5\u5FD7",
          icon: "ri:alert-line",
          color: b.value > 0 ? "#F56C6C" : "#67C23A",
          bg: b.value > 0 ? "#fef0f0" : "#f0f9eb"
        }
      ]);
      function C() {
        return __async(this, null, function* () {
          x.value = true;
          try {
            const [u, n] = yield Promise.all([
              G(),
              H({
                skipCount: 1,
                maxResultCount: 100
              })
            ]);
            s.value = u.data, m.value = n.data.items, A.value = n.data.totalCount;
          } finally {
            x.value = false;
          }
        });
      }
      return T(() => {
        C();
      }), (u, n) => {
        const E = r("el-alert"), g = r("el-card"), k = r("el-col"), M = r("el-row"), d = r("el-button"), N = r("el-tag"), y = r("el-descriptions-item"), I = r("el-descriptions"), p = r("el-table-column"), P = r("el-table"), B = W("loading");
        return U((v(), R("div", J, [
          s.value ? (v(), S(E, {
            key: 0,
            class: "mb-4",
            type: s.value.isAvailable ? "success" : "warning",
            "show-icon": "",
            closable: false,
            title: s.value.isAvailable ? `ServiceKeeper \u5C31\u7EEA \xB7 NSSM ${s.value.version || "unknown"}\uFF08\u6765\u6E90\uFF1A${s.value.source}\uFF09` : "\u672A\u68C0\u6D4B\u5230 NSSM \u53EF\u6267\u884C\u6587\u4EF6",
            description: s.value.isAvailable ? `\u5F53\u524D NSSM \u8DEF\u5F84\uFF1A${s.value.resolvedPath}` : s.value.message
          }, null, 8, [
            "type",
            "title",
            "description"
          ])) : z("", true),
          t(M, {
            gutter: 16,
            class: "mb-4"
          }, {
            default: e(() => [
              (v(true), R(O, null, Q(D.value, (l) => (v(), S(k, {
                key: l.title,
                xs: 24,
                sm: 12,
                lg: 6,
                class: "mb-3 lg:mb-0"
              }, {
                default: e(() => [
                  t(g, {
                    shadow: "hover",
                    class: "cursor-pointer transition-all",
                    onClick: n[0] || (n[0] = (ue) => i(f).push("/keeper/services"))
                  }, {
                    default: e(() => [
                      a("div", X, [
                        a("div", null, [
                          a("div", Y, c(l.title), 1),
                          a("div", Z, c(l.value), 1),
                          a("div", ee, c(l.sub), 1)
                        ]),
                        a("div", {
                          class: "w-14 h-14 rounded-lg flex items-center justify-center",
                          style: $({
                            backgroundColor: l.bg
                          })
                        }, [
                          (v(), S(q(i(_)(l.icon)), {
                            style: $({
                              color: l.color,
                              fontSize: "28px"
                            })
                          }, null, 8, [
                            "style"
                          ]))
                        ], 4)
                      ])
                    ]),
                    _: 2
                  }, 1024)
                ]),
                _: 2
              }, 1024))), 128))
            ]),
            _: 1
          }),
          t(M, {
            gutter: 16,
            class: "mb-4"
          }, {
            default: e(() => [
              t(k, {
                xs: 24,
                lg: 15,
                class: "mb-4 lg:mb-0"
              }, {
                default: e(() => [
                  t(g, {
                    shadow: "never"
                  }, {
                    header: e(() => [
                      a("div", te, [
                        le,
                        t(d, {
                          size: "small",
                          icon: i(_)("ep:refresh"),
                          onClick: C
                        }, {
                          default: e(() => [
                            o(" \u5237\u65B0\u6982\u89C8 ")
                          ]),
                          _: 1
                        }, 8, [
                          "icon"
                        ])
                      ])
                    ]),
                    default: e(() => [
                      s.value ? (v(), S(I, {
                        key: 0,
                        column: 2,
                        border: "",
                        size: "small"
                      }, {
                        default: e(() => [
                          t(y, {
                            label: "\u63A2\u6D4B\u72B6\u6001"
                          }, {
                            default: e(() => [
                              t(N, {
                                type: s.value.isAvailable ? "success" : "danger",
                                size: "small"
                              }, {
                                default: e(() => [
                                  o(c(s.value.isAvailable ? "\u53EF\u7528" : "\u672A\u5C31\u7EEA"), 1)
                                ]),
                                _: 1
                              }, 8, [
                                "type"
                              ])
                            ]),
                            _: 1
                          }),
                          t(y, {
                            label: "NSSM \u7248\u672C"
                          }, {
                            default: e(() => [
                              o(c(s.value.version || "-"), 1)
                            ]),
                            _: 1
                          }),
                          t(y, {
                            label: "\u63A2\u6D4B\u6765\u6E90"
                          }, {
                            default: e(() => [
                              t(N, {
                                size: "small",
                                effect: "plain"
                              }, {
                                default: e(() => [
                                  o(c(s.value.source), 1)
                                ]),
                                _: 1
                              })
                            ]),
                            _: 1
                          }),
                          t(y, {
                            label: "\u8DEF\u5F84\u8BE6\u60C5"
                          }, {
                            default: e(() => [
                              a("span", se, c(s.value.resolvedPath || "\u672A\u627E\u5230"), 1)
                            ]),
                            _: 1
                          })
                        ]),
                        _: 1
                      })) : z("", true)
                    ]),
                    _: 1
                  })
                ]),
                _: 1
              }),
              t(k, {
                xs: 24,
                lg: 9
              }, {
                default: e(() => [
                  t(g, {
                    shadow: "never",
                    class: "h-full"
                  }, {
                    header: e(() => [
                      ae
                    ]),
                    default: e(() => [
                      a("div", ne, [
                        t(d, {
                          type: "primary",
                          icon: i(_)("ri:apps-2-line"),
                          onClick: n[1] || (n[1] = (l) => i(f).push("/keeper/services"))
                        }, {
                          default: e(() => [
                            o(" \u8FDB\u5165\u670D\u52A1\u7BA1\u7406 ")
                          ]),
                          _: 1
                        }, 8, [
                          "icon"
                        ]),
                        t(d, {
                          plain: "",
                          icon: i(_)("ep:refresh"),
                          onClick: C
                        }, {
                          default: e(() => [
                            o(" \u91CD\u65B0\u63A2\u6D4B\u73AF\u5883 ")
                          ]),
                          _: 1
                        }, 8, [
                          "icon"
                        ]),
                        t(d, {
                          plain: "",
                          icon: i(_)("ri:admin-line"),
                          onClick: n[2] || (n[2] = (l) => i(f).push("/system/user/index"))
                        }, {
                          default: e(() => [
                            o(" \u7528\u6237\u6743\u9650\u7BA1\u7406 ")
                          ]),
                          _: 1
                        }, 8, [
                          "icon"
                        ]),
                        t(d, {
                          plain: "",
                          icon: i(_)("ri:history-fill"),
                          onClick: n[3] || (n[3] = (l) => i(f).push("/system/audit/index"))
                        }, {
                          default: e(() => [
                            o(" \u7CFB\u7EDF\u64CD\u4F5C\u65E5\u5FD7 ")
                          ]),
                          _: 1
                        }, 8, [
                          "icon"
                        ])
                      ]),
                      oe
                    ]),
                    _: 1
                  })
                ]),
                _: 1
              })
            ]),
            _: 1
          }),
          t(g, {
            shadow: "never"
          }, {
            header: e(() => [
              a("div", ie, [
                re,
                t(d, {
                  link: "",
                  type: "primary",
                  onClick: n[4] || (n[4] = (l) => i(f).push("/keeper/services"))
                }, {
                  default: e(() => [
                    o(" \u7BA1\u7406\u5168\u90E8\u670D\u52A1 ")
                  ]),
                  _: 1
                })
              ])
            ]),
            default: e(() => [
              t(P, {
                data: m.value.slice(0, 10),
                size: "small",
                "empty-text": "\u6682\u65E0\u6258\u7BA1\u670D\u52A1\uFF0C\u70B9\u51FB\u201C\u8FDB\u5165\u670D\u52A1\u7BA1\u7406\u201D\u65B0\u589E\u7B2C\u4E00\u4E2A\u6258\u7BA1\u670D\u52A1"
              }, {
                default: e(() => [
                  t(p, {
                    prop: "serviceName",
                    label: "\u670D\u52A1\u540D",
                    "min-width": "140",
                    "show-overflow-tooltip": ""
                  }),
                  t(p, {
                    prop: "displayName",
                    label: "\u5C55\u793A\u540D",
                    "min-width": "150",
                    "show-overflow-tooltip": ""
                  }),
                  t(p, {
                    label: "\u72B6\u6001",
                    width: "100",
                    align: "center"
                  }, {
                    default: e(({ row: l }) => {
                      var _a, _b;
                      return [
                        t(N, {
                          size: "small",
                          type: (_b = (_a = K[l.lastKnownStatus]) == null ? void 0 : _a.type) != null ? _b : "info"
                        }, {
                          default: e(() => {
                            var _a2, _b2;
                            return [
                              o(c((_b2 = (_a2 = K[l.lastKnownStatus]) == null ? void 0 : _a2.label) != null ? _b2 : l.lastKnownStatus), 1)
                            ];
                          }),
                          _: 2
                        }, 1032, [
                          "type"
                        ])
                      ];
                    }),
                    _: 1
                  }),
                  t(p, {
                    prop: "workDirectory",
                    label: "\u5DE5\u4F5C\u76EE\u5F55",
                    "min-width": "200",
                    "show-overflow-tooltip": ""
                  }),
                  t(p, {
                    prop: "currentVersion",
                    label: "\u7248\u672C",
                    width: "110"
                  }, {
                    default: e(({ row: l }) => [
                      o(c(l.currentVersion || "-"), 1)
                    ]),
                    _: 1
                  }),
                  t(p, {
                    prop: "lastCheckTime",
                    label: "\u6700\u540E\u5DE1\u68C0\u65F6\u95F4",
                    width: "165"
                  }, {
                    default: e(({ row: l }) => [
                      o(c(l.lastCheckTime || "\u5C1A\u672A\u5DE1\u68C0"), 1)
                    ]),
                    _: 1
                  })
                ]),
                _: 1
              }, 8, [
                "data"
              ])
            ]),
            _: 1
          })
        ])), [
          [
            B,
            x.value
          ]
        ]);
      };
    }
  });
}));
export {
  __tla,
  _e as default
};
